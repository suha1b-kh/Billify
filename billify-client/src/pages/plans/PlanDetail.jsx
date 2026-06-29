import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import DetailPage from '../../components/DetailPage';
import { planApi } from '../../api/client';

export default function PlanDetail() {
    const { id } = useParams();
    const { t } = useTranslation();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        planApi.getById(id).then((res) => setData(res.body)).catch(console.error).finally(() => setLoading(false));
    }, [id]);

    return (
        <DetailPage title={data?.name || t('common.loading')} loading={loading} backPath="/plans"
            fields={data ? [
                { label: t('common.id'), value: `#${data.id}` },
                { label: t('common.description'), value: data.description, fullWidth: true },
                { label: t('plan.monthlyPrice'), value: `$${data.monthlyPrice}` },
                { label: t('plan.maxUsers'), value: data.maxUsers === 0 ? '∞ Unlimited' : data.maxUsers },
                { label: t('common.createdAt'), value: new Date(data.createdAt).toLocaleString() },
            ] : []} />
    );
}
