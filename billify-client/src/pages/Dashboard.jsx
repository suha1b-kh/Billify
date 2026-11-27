import { useState, useEffect, useCallback } from 'react';
import { useTranslation } from 'react-i18next';
import { Grid, Box, Typography, Paper } from '@mui/material';
import { Receipt, AttachMoney, AccountBalance, TrendingUp, People, Warning } from '@mui/icons-material';
import { AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts';
import MetricCard from '../components/MetricCard';
import { dashboardApi } from '../api/client';
import { useRealtimeEvent } from '../context/RealtimeContext';

const mockChart = [
    { month: 'Jan', revenue: 4200 }, { month: 'Feb', revenue: 5800 }, { month: 'Mar', revenue: 4900 },
    { month: 'Apr', revenue: 7200 }, { month: 'May', revenue: 6100 }, { month: 'Jun', revenue: 8400 },
];

export default function Dashboard() {
    const { t } = useTranslation();
    const [stats, setStats] = useState(null);

    const load = useCallback(() => {
        dashboardApi.getStats().then((res) => setStats(res.body)).catch(console.error);
    }, []);

    useEffect(load, [load]);

    // Any invoice/payment/customer change in this tenant refreshes the metrics.
    useRealtimeEvent('DashboardUpdated', load);

    const cards = [
        { title: t('dashboard.totalInvoiced'), value: stats?.totalInvoiced, icon: Receipt, color: 'blue', prefix: '$' },
        { title: t('dashboard.totalPaid'), value: stats?.totalPaid, icon: AttachMoney, color: 'green', prefix: '$' },
        { title: t('dashboard.outstanding'), value: stats?.outstandingBalance, icon: AccountBalance, color: 'orange', prefix: '$' },
        { title: t('dashboard.mrr'), value: stats?.monthlyRecurringRevenue, icon: TrendingUp, color: 'purple', prefix: '$' },
        { title: t('dashboard.activeCustomers'), value: stats?.activeCustomers, icon: People, color: 'cyan' },
        { title: t('dashboard.overdueInvoices'), value: stats?.overdueInvoices, icon: Warning, color: 'red' },
    ];

    return (
        <Box>
            <Typography variant="h5" fontWeight={700} sx={{ mb: 3 }}>{t('dashboard.title')}</Typography>
            <Grid container spacing={3} sx={{ mb: 4 }}>
                {cards.map((card, i) => (
                    <Grid item xs={12} sm={6} md={4} key={i}>
                        <MetricCard {...card} value={card.value ?? 0} />
                    </Grid>
                ))}
            </Grid>
            <Paper elevation={0} sx={{ p: 3 }}>
                <Typography variant="h6" fontWeight={600} sx={{ mb: 2 }}>Revenue Trend</Typography>
                <ResponsiveContainer width="100%" height={300}>
                    <AreaChart data={mockChart}>
                        <defs>
                            <linearGradient id="colorRev" x1="0" y1="0" x2="0" y2="1">
                                <stop offset="5%" stopColor="#6C63FF" stopOpacity={0.3} />
                                <stop offset="95%" stopColor="#6C63FF" stopOpacity={0} />
                            </linearGradient>
                        </defs>
                        <CartesianGrid strokeDasharray="3 3" opacity={0.1} />
                        <XAxis dataKey="month" />
                        <YAxis />
                        <Tooltip />
                        <Area type="monotone" dataKey="revenue" stroke="#6C63FF" fillOpacity={1} fill="url(#colorRev)" strokeWidth={2} />
                    </AreaChart>
                </ResponsiveContainer>
            </Paper>
        </Box>
    );
}
