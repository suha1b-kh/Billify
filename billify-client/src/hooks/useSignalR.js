import { useEffect, useRef, useState } from 'react';
import * as signalR from '@microsoft/signalr';

// Must match app.MapHub<RevenueHub>("/hubs/revenue") in Billify.Api/Program.cs.
const HUB_PATH = '/hubs/revenue';

// Client-side method name every broadcast arrives under.
// Must match RevenueHub.ClientMethod on the server.
const CLIENT_METHOD = 'ReceiveEvent';

function buildHubUrl() {
    // VITE_API_URL points at the API root including /api (e.g. https://host/api).
    // The hub lives outside /api, so strip a trailing /api segment.
    // When unset, the relative path is handled by the Vite dev proxy.
    const base = import.meta.env.VITE_API_URL?.replace(/\/api\/?$/, '') ?? '';
    return `${base}${HUB_PATH}`;
}

/**
 * Opens a single SignalR connection for the given token and forwards every
 * broadcast to onEvent(eventName, payload).
 *
 * The connection is rebuilt only when the token changes, so an inline
 * onEvent callback will not cause a reconnect loop.
 */
export function useSignalR(onEvent, token) {
    const [connected, setConnected] = useState(false);

    // Held in a ref so a new callback identity never restarts the connection.
    const handlerRef = useRef(onEvent);
    useEffect(() => {
        handlerRef.current = onEvent;
    }, [onEvent]);

    useEffect(() => {
        if (!token) {
            setConnected(false);
            return undefined;
        }

        const conn = new signalR.HubConnectionBuilder()
            .withUrl(buildHubUrl(), { accessTokenFactory: () => token })
            .withAutomaticReconnect()
            .build();

        conn.on(CLIENT_METHOD, (eventName, payload) => {
            const data = typeof payload === 'string' ? JSON.parse(payload) : payload;
            handlerRef.current?.(eventName, data);
        });

        conn.onreconnecting(() => setConnected(false));
        conn.onreconnected(() => setConnected(true));
        conn.onclose(() => setConnected(false));

        // Guards against the unmount-before-start race in React strict mode.
        let cancelled = false;

        conn.start()
            .then(() => {
                if (!cancelled) setConnected(true);
            })
            .catch((err) => {
                if (!cancelled) console.error(`SignalR: could not connect to ${buildHubUrl()}`, err);
            });

        return () => {
            cancelled = true;
            setConnected(false);
            conn.stop();
        };
        // Group membership is assigned server-side from the token's tenant_id
        // claim, so there is nothing to join from here.
    }, [token]);

    return { connected };
}
