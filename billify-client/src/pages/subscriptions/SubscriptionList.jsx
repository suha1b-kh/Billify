import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import DataTable from '../../components/DataTable';
import StatusBadge from '../../components/StatusBadge';
import { subscriptionApi } from '../../api/client';

export default function SubscriptionList() {
    const { t } = useTranslation();
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        subscriptionApi.getAll().then((res) => setRows(res.body || [])).catch(console.error).finally(() => setLoading(false));
    }, []);

    const columns = [
        { field: 'id', headerName: t('common.id'), width: 80 },
        { field: 'planName', headerName: t('subscription.plan') },
        { field: 'userEmail', headerName: t('subscription.user') },
        { field: 'startDate', headerName: t('subscription.startDate'), renderCell: (row) => new Date(row.startDate).toLocaleDateString() },
        { field: 'endDate', headerName: t('subscription.endDate'), renderCell: (row) => row.endDate ? new Date(row.endDate).toLocaleDateString() : '—' },
        { field: 'status', headerName: t('common.status'), renderCell: (row) => <StatusBadge status={row.status} /> },
    ];

    return <DataTable title={t('subscription.title')} columns={columns} rows={rows} loading={loading} detailPath="/subscriptions" />;
}
