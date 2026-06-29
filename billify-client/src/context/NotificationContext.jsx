import { createContext, useContext, useState, useCallback } from 'react';
import { Snackbar, Alert } from '@mui/material';

const NotificationContext = createContext();

export function NotificationProvider({ children }) {
    const [open, setOpen] = useState(false);
    const [message, setMessage] = useState('');
    const [severity, setSeverity] = useState('info');

    const showNotification = useCallback((msg, sev = 'info') => {
        setMessage(msg);
        setSeverity(sev);
        setOpen(true);
    }, []);

    const showError = useCallback((err) => {
        const msg = err?.description || err?.message || 'An unexpected error occurred';
        showNotification(msg, 'error');
    }, [showNotification]);

    const showSuccess = useCallback((msg) => {
        showNotification(msg, 'success');
    }, [showNotification]);

    const handleClose = () => setOpen(false);

    return (
        <NotificationContext.Provider value={{ showNotification, showError, showSuccess }}>
            {children}
            <Snackbar open={open} autoHideDuration={6000} onClose={handleClose}
                anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}>
                <Alert onClose={handleClose} severity={severity} variant="filled" sx={{ width: '100%' }}>
                    {message}
                </Alert>
            </Snackbar>
        </NotificationContext.Provider>
    );
}

export const useNotification = () => useContext(NotificationContext);
