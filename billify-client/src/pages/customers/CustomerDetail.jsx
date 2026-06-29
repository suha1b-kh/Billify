import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import DetailPage from '../../components/DetailPage';
import StatusBadge from '../../components/StatusBadge';
import { customerApi } from '../../api/client';

export default function CustomerDetail() {
    const { id } = useParams();
    const { t } = useTranslation();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        customerApi.getById(id).then((res) => setData(res.body)).catch(console.error).finally(() => setLoading(false));
    }, [id]);

    return (
        <DetailPage title={`${data?.name || t('common.loading')}`} loading={loading} backPath="/customers"
            badge={data && <StatusBadge status={data.status} />}
            fields={data ? [
                { label: t('common.id'), value: `#${data.id}` },
                { label: t('common.email'), value: data.email },
                { label: t('common.status'), value: data.status },
                { label: t('customer.creditLimit'), value: `$${data.creditLimit?.toLocaleString()}` },
                { label: t('customer.balance'), value: `$${data.balance?.toLocaleString()}` },
            ] : []} />
    );
}
