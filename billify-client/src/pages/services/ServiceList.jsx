import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import DataTable from '../../components/DataTable';
import StatusBadge from '../../components/StatusBadge';
import FormDialog from '../../components/FormDialog';
import { serviceApi } from '../../api/client';

export default function ServiceList() {
    const { t } = useTranslation();
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [dialogOpen, setDialogOpen] = useState(false);

    const load = () => {
        setLoading(true);
        serviceApi.getAll().then((res) => setRows(res.body || [])).catch(console.error).finally(() => setLoading(false));
    };
    useEffect(load, []);

    const columns = [
        { field: 'id', headerName: t('common.id'), width: 80 },
        { field: 'name', headerName: t('common.name') },
        { field: 'pricingType', headerName: t('service.pricingType') },
        { field: 'unitPrice', headerName: t('service.unitPrice'), renderCell: (row) => `$${row.unitPrice}` },
        { field: 'isActive', headerName: t('common.status'), renderCell: (row) => <StatusBadge status={row.isActive ? 'Active' : 'Suspended'} /> },
    ];

    const fields = [
        { name: 'name', label: t('service.nameLabel'), required: true },
        {
            name: 'pricingType', label: t('service.pricingType'), type: 'select', required: true, options: [
                { value: 'Flat', label: t('service.flat') }, { value: 'UsageBased', label: t('service.usageBased') }]
        },
        { name: 'unitPrice', label: t('service.unitPrice'), type: 'number', required: true },
    ];

    return (
        <>
            <DataTable title={t('service.title')} columns={columns} rows={rows} loading={loading}
                onCreateClick={() => setDialogOpen(true)} detailPath="/services" />
            <FormDialog open={dialogOpen} onClose={() => setDialogOpen(false)} title={t('service.createTitle')}
                fields={fields} onSubmit={async (vals) => { await serviceApi.create({ ...vals, unitPrice: Number(vals.unitPrice) }); load(); }} />
        </>
    );
}
