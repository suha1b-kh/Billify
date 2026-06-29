import { useState, useEffect, useCallback, useRef } from 'react';
import * as signalR from '@microsoft/signalr';

export function useSignalR(onEvent) {
    const [connected, setConnected] = useState(false);
    const connRef = useRef(null);

    const connect = useCallback(() => {
        const token = localStorage.getItem('billify-token');
        const hubUrl = import.meta.env.VITE_API_URL
            ? `${import.meta.env.VITE_API_URL.replace('/api', '')}/hubs/revenue`
            : '/revenueHub';
        const conn = new signalR.HubConnectionBuilder()
            .withUrl(hubUrl, { accessTokenFactory: () => token })
            .withAutomaticReconnect()
            .build();

        conn.on('ReceiveEvent', (eventType, payload) => {
            onEvent?.(eventType, typeof payload === 'string' ? JSON.parse(payload) : payload);
        });

        conn.onclose(() => setConnected(false));
        conn.onreconnected(() => {
            setConnected(true);
            const p = token ? JSON.parse(atob(token.split('.')[1])) : null;
            if (p?.tenant_id) conn.invoke('JoinGroup', p.tenant_id);
        });

        conn.start().then(() => {
            setConnected(true);
            connRef.current = conn;
            const p = token ? JSON.parse(atob(token.split('.')[1])) : null;
            if (p?.tenant_id) conn.invoke('JoinGroup', p.tenant_id);
        }).catch(console.error);

        return conn;
    }, [onEvent]);

    useEffect(() => {
        const conn = connect();
        return () => { conn?.stop(); };
    }, [connect]);

    return { connected };
}
