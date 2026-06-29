import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import DataTable from '../../components/DataTable';
import FormDialog from '../../components/FormDialog';
import { planApi } from '../../api/client';

export default function PlanList() {
    const { t } = useTranslation();
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [dialogOpen, setDialogOpen] = useState(false);

    const load = () => {
        setLoading(true);
        planApi.getAll().then((res) => setRows(res.body || [])).catch(console.error).finally(() => setLoading(false));
    };
    useEffect(load, []);

    const columns = [
        { field: 'id', headerName: t('common.id'), width: 80 },
        { field: 'name', headerName: t('common.name') },
        { field: 'description', headerName: t('common.description') },
        { field: 'monthlyPrice', headerName: t('plan.monthlyPrice'), renderCell: (row) => `$${row.monthlyPrice}` },
        { field: 'maxUsers', headerName: t('plan.maxUsers'), renderCell: (row) => row.maxUsers === 0 ? '∞' : row.maxUsers },
    ];

    const fields = [
        { name: 'name', label: t('common.name'), required: true },
        { name: 'description', label: t('common.description'), multiline: true, rows: 2 },
        { name: 'monthlyPrice', label: t('plan.monthlyPrice'), type: 'number', required: true },
        { name: 'maxUsers', label: t('plan.maxUsers'), type: 'number', required: true },
    ];

    return (
        <>
            <DataTable title={t('plan.title')} columns={columns} rows={rows} loading={loading}
                onCreateClick={() => setDialogOpen(true)} detailPath="/plans" />
            <FormDialog open={dialogOpen} onClose={() => setDialogOpen(false)} title={t('plan.createTitle')}
                fields={fields} onSubmit={async (vals) => { await planApi.create({ ...vals, monthlyPrice: Number(vals.monthlyPrice), maxUsers: Number(vals.maxUsers) }); load(); }} />
        </>
    );
}
