import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import DetailPage from '../../components/DetailPage';
import StatusBadge from '../../components/StatusBadge';
import { serviceApi } from '../../api/client';

export default function ServiceDetail() {
    const { id } = useParams();
    const { t } = useTranslation();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        serviceApi.getById(id).then((res) => setData(res.body)).catch(console.error).finally(() => setLoading(false));
    }, [id]);

    return (
        <DetailPage title={data?.name || t('common.loading')} loading={loading} backPath="/services"
            badge={data && <StatusBadge status={data.isActive ? 'Active' : 'Suspended'} />}
            fields={data ? [
                { label: t('common.id'), value: `#${data.id}` },
                { label: t('service.pricingType'), value: data.pricingType },
                { label: t('service.unitPrice'), value: `$${data.unitPrice}` },
                { label: t('common.status'), value: data.isActive ? t('common.active') : t('common.inactive') },
            ] : []} />
    );
}
