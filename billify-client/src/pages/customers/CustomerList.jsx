import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import DataTable from '../../components/DataTable';
import StatusBadge from '../../components/StatusBadge';
import FormDialog from '../../components/FormDialog';
import { customerApi } from '../../api/client';
import { useRealtimeEvent } from '../../context/RealtimeContext';

export default function CustomerList() {
    const { t } = useTranslation();
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [dialogOpen, setDialogOpen] = useState(false);

    const load = () => {
        setLoading(true);
        customerApi.getAll().then((res) => setRows(res.body || [])).catch(console.error).finally(() => setLoading(false));
    };
    useEffect(load, []);

    useRealtimeEvent('CustomerCreated', load);
    useRealtimeEvent('CustomerBalanceUpdated', load);

    const columns = [
        { field: 'id', headerName: t('common.id'), width: 80 },
        { field: 'name', headerName: t('common.name') },
        { field: 'email', headerName: t('common.email') },
        { field: 'status', headerName: t('common.status'), renderCell: (row) => <StatusBadge status={row.status} /> },
        { field: 'creditLimit', headerName: t('customer.creditLimit'), renderCell: (row) => `$${row.creditLimit?.toLocaleString()}` },
        { field: 'balance', headerName: t('customer.balance'), renderCell: (row) => `$${row.balance?.toLocaleString()}` },
    ];

    const fields = [
        { name: 'name', label: t('customer.nameLabel'), required: true },
        { name: 'email', label: t('customer.emailLabel'), type: 'email', required: true },
        { name: 'creditLimit', label: t('customer.creditLimitLabel'), type: 'number', required: true },
    ];

    return (
        <>
            <DataTable title={t('customer.title')} columns={columns} rows={rows} loading={loading}
                onCreateClick={() => setDialogOpen(true)} detailPath="/customers" />
            <FormDialog open={dialogOpen} onClose={() => setDialogOpen(false)} title={t('customer.createTitle')}
                fields={fields} onSubmit={async (vals) => { await customerApi.create({ ...vals, creditLimit: Number(vals.creditLimit) }); load(); }} />
        </>
    );
}
