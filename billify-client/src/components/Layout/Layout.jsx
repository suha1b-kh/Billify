import { useState } from 'react';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
    Box, Drawer, AppBar, Toolbar, Typography, List, ListItemButton, ListItemIcon,
    ListItemText, IconButton, Divider, Avatar, Chip, useTheme,
} from '@mui/material';
import {
    Dashboard, People, Inventory2, Receipt, Payment, CardMembership, Subscriptions,
    DarkMode, LightMode, Translate, Logout, Menu as MenuIcon,
} from '@mui/icons-material';
import { useAuth } from '../../context/AuthContext';

const DRAWER_WIDTH = 260;

const navItems = [
    { key: 'dashboard', icon: <Dashboard />, path: '/' },
    { key: 'customers', icon: <People />, path: '/customers' },
    { key: 'services', icon: <Inventory2 />, path: '/services' },
    { key: 'invoices', icon: <Receipt />, path: '/invoices' },
    { key: 'payments', icon: <Payment />, path: '/payments' },
    { key: 'plans', icon: <CardMembership />, path: '/plans' },
    { key: 'subscriptions', icon: <Subscriptions />, path: '/subscriptions' },
];

export default function Layout({ mode, toggleMode, lang, toggleLang }) {
    const { t } = useTranslation();
    const navigate = useNavigate();
    const location = useLocation();
    const theme = useTheme();
    const { user, logout } = useAuth();
    const [mobileOpen, setMobileOpen] = useState(false);

    const drawer = (
        <Box sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
            <Box sx={{ p: 2.5, display: 'flex', alignItems: 'center', gap: 1.5 }}>
                <Avatar sx={{ bgcolor: 'primary.main', width: 40, height: 40, fontWeight: 700, fontSize: '1.1rem' }}>B</Avatar>
                <Box>
                    <Typography variant="h6" sx={{ fontWeight: 800, lineHeight: 1, background: 'linear-gradient(135deg, #6C63FF, #FF6584)', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent' }}>
                        {t('app.title')}
                    </Typography>
                    <Typography variant="caption" color="text.secondary">{t('app.subtitle')}</Typography>
                </Box>
            </Box>
            <Divider />
            <List sx={{ flex: 1, px: 1.5, py: 1 }}>
                {navItems.map(({ key, icon, path }) => {
                    const active = path === '/' ? location.pathname === '/' : location.pathname.startsWith(path);
                    return (
                        <ListItemButton key={key} onClick={() => { navigate(path); setMobileOpen(false); }}
                            sx={{
                                borderRadius: 2, mb: 0.5, mx: 0,
                                ...(active && {
                                    bgcolor: 'primary.main', color: '#fff',
                                    '& .MuiListItemIcon-root': { color: '#fff' },
                                    '&:hover': { bgcolor: 'primary.dark' },
                                }),
                            }}>
                            <ListItemIcon sx={{ minWidth: 40 }}>{icon}</ListItemIcon>
                            <ListItemText primary={t(`nav.${key}`)} primaryTypographyProps={{ fontWeight: active ? 600 : 400 }} />
                        </ListItemButton>
                    );
                })}
            </List>
            <Divider />
            <Box sx={{ p: 2 }}>
                <Typography variant="caption" color="text.secondary">{user?.email}</Typography>
            </Box>
        </Box>
    );

    return (
        <Box sx={{ display: 'flex', minHeight: '100vh' }}>
            <AppBar position="fixed" elevation={0}
                sx={{
                    width: { md: `calc(100% - ${DRAWER_WIDTH}px)` }, ml: { md: `${DRAWER_WIDTH}px` },
                    bgcolor: 'background.paper', borderBottom: `1px solid ${theme.palette.divider}`
                }}>
                <Toolbar>
                    <IconButton edge="start" onClick={() => setMobileOpen(!mobileOpen)} sx={{ mr: 2, display: { md: 'none' } }}>
                        <MenuIcon />
                    </IconButton>
                    <Box sx={{ flex: 1 }} />
                    <IconButton onClick={toggleLang} sx={{ mr: 1 }}>
                        <Chip label={t('lang.switch')} size="small" variant="outlined" clickable sx={{ fontWeight: 600 }} />
                    </IconButton>
                    <IconButton onClick={toggleMode} color="inherit">
                        {mode === 'dark' ? <LightMode /> : <DarkMode />}
                    </IconButton>
                    <IconButton onClick={logout} color="inherit" sx={{ ml: 1 }}>
                        <Logout />
                    </IconButton>
                </Toolbar>
            </AppBar>

            <Box component="nav" sx={{ width: { md: DRAWER_WIDTH }, flexShrink: { md: 0 } }}>
                <Drawer variant="temporary" open={mobileOpen} onClose={() => setMobileOpen(false)}
                    sx={{ display: { xs: 'block', md: 'none' }, '& .MuiDrawer-paper': { width: DRAWER_WIDTH } }}>
                    {drawer}
                </Drawer>
                <Drawer variant="permanent"
                    sx={{ display: { xs: 'none', md: 'block' }, '& .MuiDrawer-paper': { width: DRAWER_WIDTH, borderRight: `1px solid ${theme.palette.divider}` } }}
                    open>{drawer}</Drawer>
            </Box>

            <Box component="main" sx={{ flexGrow: 1, p: 3, pt: 10, width: { md: `calc(100% - ${DRAWER_WIDTH}px)` }, bgcolor: 'background.default', minHeight: '100vh' }}>
                <Outlet />
            </Box>
        </Box>
    );
}
