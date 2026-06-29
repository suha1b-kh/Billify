import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import DetailPage from '../../components/DetailPage';
import StatusBadge from '../../components/StatusBadge';
import { subscriptionApi } from '../../api/client';

export default function SubscriptionDetail() {
    const { id } = useParams();
    const { t } = useTranslation();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        subscriptionApi.getById(id).then((res) => setData(res.body)).catch(console.error).finally(() => setLoading(false));
    }, [id]);

    return (
        <DetailPage title={`${t('subscription.title')} #${data?.id || ''}`} loading={loading} backPath="/subscriptions"
            badge={data && <StatusBadge status={data.status} />}
            fields={data ? [
                { label: t('common.id'), value: `#${data.id}` },
                { label: t('subscription.plan'), value: data.planName },
                { label: t('subscription.user'), value: data.userEmail },
                { label: t('subscription.startDate'), value: new Date(data.startDate).toLocaleDateString() },
                { label: t('subscription.endDate'), value: data.endDate ? new Date(data.endDate).toLocaleDateString() : '—' },
                { label: t('common.status'), value: data.status },
                { label: t('common.createdAt'), value: new Date(data.createdAt).toLocaleString() },
            ] : []} />
    );
}
