import { createTheme } from '@mui/material/styles';

const getTheme = (mode, lang) => createTheme({
    direction: lang === 'ar' ? 'rtl' : 'ltr',
    palette: {
        mode,
        primary: { main: '#6C63FF', light: '#8B83FF', dark: '#4A42D4' },
        secondary: { main: '#FF6584', light: '#FF8FA3', dark: '#D44A66' },
        ...(mode === 'dark' ? {
            background: { default: '#0A0E1A', paper: '#111827' },
            text: { primary: '#F3F4F6', secondary: '#9CA3AF' },
        } : {
            background: { default: '#F8FAFC', paper: '#FFFFFF' },
            text: { primary: '#1F2937', secondary: '#6B7280' },
        }),
        success: { main: '#10B981' },
        warning: { main: '#F59E0B' },
        error: { main: '#EF4444' },
        info: { main: '#3B82F6' },
    },
    typography: {
        fontFamily: lang === 'ar' ? '"Cairo", "Inter", sans-serif' : '"Inter", "Cairo", sans-serif',
        h4: { fontWeight: 700 },
        h5: { fontWeight: 600 },
        h6: { fontWeight: 600 },
        subtitle1: { fontWeight: 500 },
    },
    shape: { borderRadius: 12 },
    components: {
        MuiCard: {
            styleOverrides: {
                root: ({ theme }) => ({
                    backgroundImage: 'none',
                    border: `1px solid ${theme.palette.mode === 'dark' ? 'rgba(255,255,255,0.08)' : 'rgba(0,0,0,0.06)'}`,
                    transition: 'transform 0.2s, box-shadow 0.2s',
                    '&:hover': {
                        transform: 'translateY(-2px)',
                        boxShadow: theme.palette.mode === 'dark'
                            ? '0 8px 25px rgba(108,99,255,0.15)'
                            : '0 8px 25px rgba(0,0,0,0.08)',
                    },
                }),
            },
        },
        MuiButton: {
            styleOverrides: {
                root: { textTransform: 'none', fontWeight: 600, borderRadius: 8, padding: '8px 20px' },
                containedPrimary: {
                    background: 'linear-gradient(135deg, #6C63FF 0%, #8B83FF 100%)',
                    '&:hover': { background: 'linear-gradient(135deg, #5B52E8 0%, #7A73EE 100%)' },
                },
            },
        },
        MuiChip: {
            styleOverrides: {
                root: { fontWeight: 600, borderRadius: 8 },
            },
        },
        MuiTableHead: {
            styleOverrides: {
                root: ({ theme }) => ({
                    '& .MuiTableCell-head': {
                        fontWeight: 700,
                        backgroundColor: theme.palette.mode === 'dark' ? '#1A2332' : '#F1F5F9',
                        color: theme.palette.text.secondary,
                        textTransform: 'uppercase',
                        fontSize: '0.75rem',
                        letterSpacing: '0.05em',
                    },
                }),
            },
        },
    },
});

export default getTheme;
