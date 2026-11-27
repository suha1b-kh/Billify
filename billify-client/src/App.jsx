import { useState, useMemo, useCallback } from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider, CssBaseline } from '@mui/material';
import { useTranslation } from 'react-i18next';
import { CacheProvider } from '@emotion/react';
import createCache from '@emotion/cache';
import { prefixer } from 'stylis';
import rtlPlugin from 'stylis-plugin-rtl';
import getTheme from './theme/theme';
import { AuthProvider, useAuth } from './context/AuthContext';
import { NotificationProvider } from './context/NotificationContext';
import { RealtimeProvider } from './context/RealtimeContext';
import Layout from './components/Layout/Layout';
import Login from './pages/Login';
import Dashboard from './pages/Dashboard';
import CustomerList from './pages/customers/CustomerList';
import CustomerDetail from './pages/customers/CustomerDetail';
import ServiceList from './pages/services/ServiceList';
import ServiceDetail from './pages/services/ServiceDetail';
import InvoiceList from './pages/invoices/InvoiceList';
import InvoiceDetail from './pages/invoices/InvoiceDetail';
import PaymentList from './pages/payments/PaymentList';
import PaymentDetail from './pages/payments/PaymentDetail';
import PlanList from './pages/plans/PlanList';
import PlanDetail from './pages/plans/PlanDetail';
import SubscriptionList from './pages/subscriptions/SubscriptionList';
import SubscriptionDetail from './pages/subscriptions/SubscriptionDetail';

const ltrCache = createCache({ key: 'mui-ltr' });
const rtlCache = createCache({ key: 'mui-rtl', stylisPlugins: [prefixer, rtlPlugin] });

function ProtectedRoute({ children }) {
    const { isAuthenticated } = useAuth();
    return isAuthenticated ? children : <Navigate to="/login" />;
}

function AppRoutes({ mode, toggleMode, lang, toggleLang }) {
    return (
        <Routes>
            <Route path="/login" element={<Login />} />
            <Route path="/" element={<ProtectedRoute><Layout mode={mode} toggleMode={toggleMode} lang={lang} toggleLang={toggleLang} /></ProtectedRoute>}>
                <Route index element={<Dashboard />} />
                <Route path="customers" element={<CustomerList />} />
                <Route path="customers/:id" element={<CustomerDetail />} />
                <Route path="services" element={<ServiceList />} />
                <Route path="services/:id" element={<ServiceDetail />} />
                <Route path="invoices" element={<InvoiceList />} />
                <Route path="invoices/:id" element={<InvoiceDetail />} />
                <Route path="payments" element={<PaymentList />} />
                <Route path="payments/:id" element={<PaymentDetail />} />
                <Route path="plans" element={<PlanList />} />
                <Route path="plans/:id" element={<PlanDetail />} />
                <Route path="subscriptions" element={<SubscriptionList />} />
                <Route path="subscriptions/:id" element={<SubscriptionDetail />} />
            </Route>
        </Routes>
    );
}

export default function App() {
    const { i18n } = useTranslation();
    const [mode, setMode] = useState(localStorage.getItem('billify-theme') || 'dark');
    const [lang, setLang] = useState(localStorage.getItem('billify-lang') || 'en');

    const toggleMode = useCallback(() => {
        setMode((prev) => {
            const next = prev === 'dark' ? 'light' : 'dark';
            localStorage.setItem('billify-theme', next);
            return next;
        });
    }, []);

    const toggleLang = useCallback(() => {
        setLang((prev) => {
            const next = prev === 'en' ? 'ar' : 'en';
            localStorage.setItem('billify-lang', next);
            i18n.changeLanguage(next);
            document.documentElement.dir = next === 'ar' ? 'rtl' : 'ltr';
            document.documentElement.lang = next;
            return next;
        });
    }, [i18n]);

    const theme = useMemo(() => getTheme(mode, lang), [mode, lang]);
    const cache = lang === 'ar' ? rtlCache : ltrCache;

    return (
        <CacheProvider value={cache}>
            <ThemeProvider theme={theme}>
                <CssBaseline />
                <AuthProvider>
                    <RealtimeProvider>
                        <NotificationProvider>
                            <BrowserRouter>
                                <AppRoutes mode={mode} toggleMode={toggleMode} lang={lang} toggleLang={toggleLang} />
                            </BrowserRouter>
                        </NotificationProvider>
                    </RealtimeProvider>
                </AuthProvider>
            </ThemeProvider>
        </CacheProvider>
    );
}
