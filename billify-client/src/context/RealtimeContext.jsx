import { createContext, useCallback, useContext, useEffect, useMemo, useRef } from 'react';
import { useAuth } from './AuthContext';
import { useSignalR } from '../hooks/useSignalR';

const RealtimeContext = createContext(null);

/**
 * Owns the single app-wide SignalR connection and fans every broadcast out to
 * whichever components have subscribed to that event name.
 *
 * One connection for the whole app: mounting the hook per page would open a
 * separate WebSocket per page.
 */
export function RealtimeProvider({ children }) {
    const { token } = useAuth();

    // eventName -> Set<handler>
    const subscribers = useRef(new Map());

    // Stable identity, so useSignalR never rebuilds the connection because of it.
    const dispatch = useCallback((eventName, payload) => {
        const handlers = subscribers.current.get(eventName);
        if (!handlers) return;
        // Copy first: a handler may unsubscribe while we iterate.
        for (const handler of [...handlers]) {
            try {
                handler(payload);
            } catch (err) {
                console.error(`Realtime handler for "${eventName}" threw:`, err);
            }
        }
    }, []);

    const { connected } = useSignalR(dispatch, token);

    const subscribe = useCallback((eventName, handler) => {
        let handlers = subscribers.current.get(eventName);
        if (!handlers) {
            handlers = new Set();
            subscribers.current.set(eventName, handlers);
        }
        handlers.add(handler);

        return () => {
            handlers.delete(handler);
            if (handlers.size === 0) subscribers.current.delete(eventName);
        };
    }, []);

    const value = useMemo(() => ({ connected, subscribe }), [connected, subscribe]);

    return <RealtimeContext.Provider value={value}>{children}</RealtimeContext.Provider>;
}

export function useRealtime() {
    const ctx = useContext(RealtimeContext);
    if (!ctx) throw new Error('useRealtime must be used inside <RealtimeProvider>');
    return ctx;
}

/**
 * Runs handler(payload) whenever the server broadcasts eventName.
 *
 * handler is kept in a ref, so passing an inline function is safe — it will not
 * resubscribe on every render.
 */
export function useRealtimeEvent(eventName, handler) {
    const { subscribe } = useRealtime();

    const handlerRef = useRef(handler);
    useEffect(() => {
        handlerRef.current = handler;
    }, [handler]);

    useEffect(
        () => subscribe(eventName, (payload) => handlerRef.current?.(payload)),
        [eventName, subscribe]
    );
}
