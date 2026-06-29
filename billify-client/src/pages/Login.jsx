import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Box, Card, CardContent, TextField, Button, Typography, Alert, CircularProgress, useTheme } from '@mui/material';
import { authApi } from '../api/client';
import { useAuth } from '../context/AuthContext';

export default function Login() {
    const { t } = useTranslation();
    const navigate = useNavigate();
    const theme = useTheme();
    const { login } = useAuth();
    const [email, setEmail] = useState('admin@billify.com');
    const [password, setPassword] = useState('Admin@123');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true); setError('');
        try {
            const res = await authApi.login({ email, password });
            login(res.body.token, { id: res.body.id, email: res.body.email, tenantId: res.body.tenantId, role: res.body.role });
            navigate('/');
        } catch (err) {
            setError(err?.description || 'Invalid credentials');
        } finally { setLoading(false); }
    };

    return (
        <Box sx={{
            minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center',
            background: theme.palette.mode === 'dark'
                ? 'linear-gradient(135deg, #0A0E1A 0%, #1A1040 50%, #0A0E1A 100%)'
                : 'linear-gradient(135deg, #F8FAFC 0%, #E8E0FF 50%, #F8FAFC 100%)',
        }}>
            <Card sx={{ width: 420, p: 2 }}>
                <CardContent>
                    <Box sx={{ textAlign: 'center', mb: 4 }}>
                        <Typography variant="h4" sx={{ fontWeight: 800, background: 'linear-gradient(135deg, #6C63FF, #FF6584)', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent', mb: 1 }}>
                            {t('app.title')}
                        </Typography>
                        <Typography variant="h6" fontWeight={600}>{t('auth.welcome')}</Typography>
                        <Typography variant="body2" color="text.secondary">{t('auth.subtitle')}</Typography>
                    </Box>
                    {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
                    <form onSubmit={handleSubmit}>
                        <TextField label={t('auth.email')} fullWidth value={email} onChange={(e) => setEmail(e.target.value)} sx={{ mb: 2 }} />
                        <TextField label={t('auth.password')} type="password" fullWidth value={password} onChange={(e) => setPassword(e.target.value)} sx={{ mb: 3 }} />
                        <Button type="submit" variant="contained" fullWidth size="large" disabled={loading}>
                            {loading ? <CircularProgress size={24} /> : t('auth.login')}
                        </Button>
                    </form>
                </CardContent>
            </Card>
        </Box>
    );
}
