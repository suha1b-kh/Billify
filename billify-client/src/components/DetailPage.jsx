import { Box, Typography, IconButton, Paper, Divider, Grid, Chip, CircularProgress } from '@mui/material';
import { ArrowBack } from '@mui/icons-material';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';

export default function DetailPage({ title, loading, fields, backPath, badge }) {
    const navigate = useNavigate();
    const { t } = useTranslation();

    if (loading) {
        return <Box sx={{ display: 'flex', justifyContent: 'center', py: 10 }}><CircularProgress /></Box>;
    }

    return (
        <Box>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 3 }}>
                <IconButton onClick={() => navigate(backPath)}><ArrowBack /></IconButton>
                <Typography variant="h5" fontWeight={700}>{title}</Typography>
                {badge}
            </Box>
            <Paper elevation={0} sx={{ p: 3 }}>
                <Grid container spacing={3}>
                    {fields.map(({ label, value, fullWidth }, i) => (
                        <Grid item xs={12} sm={fullWidth ? 12 : 6} key={i}>
                            <Typography variant="caption" color="text.secondary" fontWeight={600} sx={{ textTransform: 'uppercase', letterSpacing: '0.05em' }}>
                                {label}
                            </Typography>
                            <Typography variant="body1" fontWeight={500} sx={{ mt: 0.5 }}>{value ?? '—'}</Typography>
                            {i < fields.length - 1 && <Divider sx={{ mt: 2, display: { sm: 'none' } }} />}
                        </Grid>
                    ))}
                </Grid>
            </Paper>
        </Box>
    );
}
