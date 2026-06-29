import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import DetailPage from '../../components/DetailPage';
import StatusBadge from '../../components/StatusBadge';
import { paymentApi } from '../../api/client';

export default function PaymentDetail() {
    const { id } = useParams();
    const { t } = useTranslation();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        paymentApi.getById(id).then((res) => setData(res.body)).catch(console.error).finally(() => setLoading(false));
    }, [id]);

    return (
        <DetailPage title={`${t('payment.title')} #${data?.id || ''}`} loading={loading} backPath="/payments"
            badge={data && <StatusBadge status={data.status} />}
            fields={data ? [
                { label: t('common.id'), value: `#${data.id}` },
                { label: t('invoice.customer'), value: data.customerName },
                { label: t('payment.invoiceId'), value: `#${data.invoiceId}` },
                { label: t('common.amount'), value: `$${data.amount?.toLocaleString()}` },
                { label: t('payment.method'), value: data.method },
                { label: t('common.status'), value: data.status },
                { label: t('common.date'), value: new Date(data.createdAt).toLocaleString() },
            ] : []} />
    );
}
