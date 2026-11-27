import { useState, useEffect, useCallback } from 'react';
import { useTranslation } from 'react-i18next';
import DataTable from '../../components/DataTable';
import StatusBadge from '../../components/StatusBadge';
import FormDialog from '../../components/FormDialog';
import { invoiceApi, customerApi, serviceApi } from '../../api/client';
import { useNotification } from '../../context/NotificationContext';
import { useRealtimeEvent } from '../../context/RealtimeContext';

export default function InvoiceList() {
    const { t } = useTranslation();
    const { showError, showSuccess } = useNotification();
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [customers, setCustomers] = useState([]);
    const [services, setServices] = useState([]);

    const load = useCallback(() => {
        setLoading(true);
        invoiceApi.getAll()
            .then((res) => setRows(res.body || []))
            .catch(showError)
            .finally(() => setLoading(false));
    }, [showError]);

    useEffect(load, [load]);

    useRealtimeEvent('InvoiceCreated', load);
    useRealtimeEvent('InvoicePaid', load);

    const handleOpenDialog = async () => {
        try {
            const [custRes, svcRes] = await Promise.all([customerApi.getAll(), serviceApi.getAll()]);
            setCustomers(custRes.body || []);
            setServices(svcRes.body || []);
            setDialogOpen(true);
        } catch (e) {
            showError(e);
        }
    };

    const columns = [
        { field: 'id', headerName: t('common.id'), width: 80 },
        { field: 'invoiceNumber', headerName: t('invoice.invoiceNumber') },
        { field: 'customerName', headerName: t('invoice.customer') },
        { field: 'totalAmount', headerName: t('invoice.totalAmount'), renderCell: (row) => `$${row.totalAmount?.toLocaleString()}` },
        { field: 'issuedDate', headerName: t('invoice.issuedDate'), renderCell: (row) => new Date(row.issuedDate).toLocaleDateString() },
        { field: 'dueDate', headerName: t('invoice.dueDate'), renderCell: (row) => new Date(row.dueDate).toLocaleDateString() },
        { field: 'status', headerName: t('common.status'), renderCell: (row) => <StatusBadge status={row.status} /> },
    ];

    const fields = [
        {
            name: 'customerAccountId', label: t('invoice.customer'), type: 'select', required: true,
            options: customers.map(c => ({ value: c.id, label: c.name }))
        },
        {
            name: 'serviceId', label: 'Service', type: 'select', required: true,
            options: services.map(s => ({ value: s.id, label: `${s.name} ($${s.unitPrice})` }))
        },
        { name: 'quantity', label: 'Quantity', type: 'number', required: true, defaultValue: '1' },
        { name: 'dueDate', label: t('invoice.dueDate'), type: 'date', required: true },
        { name: 'taxRate', label: 'Tax Rate (%)', type: 'number', defaultValue: '0' },
    ];

    const handleSubmit = async (vals) => {
        await invoiceApi.create({
            customerAccountId: Number(vals.customerAccountId),
            lines: [{ serviceId: Number(vals.serviceId), quantity: Number(vals.quantity) }],
            dueDate: new Date(vals.dueDate).toISOString(),
            taxRate: Number(vals.taxRate) / 100
        });
        showSuccess('Invoice created successfully');
        load();
    };

    return (
        <>
            <DataTable title={t('invoice.title')} columns={columns} rows={rows} loading={loading}
                onCreateClick={handleOpenDialog} detailPath="/invoices" />
            <FormDialog open={dialogOpen} onClose={() => setDialogOpen(false)} title={t('invoice.createTitle')}
                fields={fields} onSubmit={handleSubmit} />
        </>
    );
}
