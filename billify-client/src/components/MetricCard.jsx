import { Card, CardContent, Typography, Box, useTheme } from '@mui/material';

const colors = {
    blue: { bg: 'linear-gradient(135deg, #3B82F6, #6366F1)', icon: '#3B82F6' },
    green: { bg: 'linear-gradient(135deg, #10B981, #34D399)', icon: '#10B981' },
    orange: { bg: 'linear-gradient(135deg, #F59E0B, #FBBF24)', icon: '#F59E0B' },
    purple: { bg: 'linear-gradient(135deg, #6C63FF, #8B83FF)', icon: '#6C63FF' },
    red: { bg: 'linear-gradient(135deg, #EF4444, #F87171)', icon: '#EF4444' },
    cyan: { bg: 'linear-gradient(135deg, #06B6D4, #22D3EE)', icon: '#06B6D4' },
};

export default function MetricCard({ title, value, icon: Icon, color = 'blue', prefix = '' }) {
    const theme = useTheme();
    const c = colors[color] || colors.blue;

    return (
        <Card sx={{ position: 'relative', overflow: 'hidden' }}>
            <Box sx={{ position: 'absolute', top: -20, right: -20, width: 100, height: 100, borderRadius: '50%', background: c.bg, opacity: 0.1 }} />
            <CardContent sx={{ p: 3 }}>
                <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', mb: 2 }}>
                    <Typography variant="body2" color="text.secondary" fontWeight={500}>{title}</Typography>
                    {Icon && <Box sx={{ p: 1, borderRadius: 2, background: c.bg, display: 'flex' }}>
                        <Icon sx={{ color: '#fff', fontSize: 20 }} />
                    </Box>}
                </Box>
                <Typography variant="h4" fontWeight={800}>
                    {prefix}{typeof value === 'number' ? value.toLocaleString(undefined, { minimumFractionDigits: value % 1 !== 0 ? 2 : 0 }) : value}
                </Typography>
            </CardContent>
        </Card>
    );
}
