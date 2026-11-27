import { useState, useEffect, useCallback } from 'react';
import { useTranslation } from 'react-i18next';
import { Button, Dialog, DialogTitle, DialogContent, DialogActions, Typography, Alert } from '@mui/material';
import { Undo } from '@mui/icons-material';
import DataTable from '../../components/DataTable';
import StatusBadge from '../../components/StatusBadge';
import FormDialog from '../../components/FormDialog';
import { paymentApi, invoiceApi } from '../../api/client';
import { useNotification } from '../../context/NotificationContext';
import { useRealtimeEvent } from '../../context/RealtimeContext';

export default function PaymentList() {
    const { t } = useTranslation();
    const { showError, showSuccess } = useNotification();
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [invoices, setInvoices] = useState([]);

    // Refund states
    const [refundDialog, setRefundDialog] = useState({ open: false, payment: null });
    const [refunding, setRefunding] = useState(false);

    const load = useCallback(() => {
        setLoading(true);
        paymentApi.getAll()
            .then((res) => setRows(res.body || []))
            .catch(showError)
            .finally(() => setLoading(false));
    }, [showError]);

    useEffect(load, [load]);

    useRealtimeEvent('InvoicePaid', load);

    const handleOpenDialog = async () => {
        try {
            const invRes = await invoiceApi.getAll();
            const allInvoices = invRes.body || [];
            setInvoices(allInvoices.filter(i => i.status === 'Issued' || i.status === 'Overdue'));
            setDialogOpen(true);
        } catch (e) {
            showError(e);
        }
    };

    const handleRefund = async () => {
        if (!refundDialog.payment) return;
        setRefunding(true);
        try {
            await paymentApi.refund(refundDialog.payment.id, {});
            showSuccess('Refund processed successfully');
            setRefundDialog({ open: false, payment: null });
            load();
        } catch (err) {
            showError(err);
        } finally {
            setRefunding(false);
        }
    };

    const columns = [
        { field: 'id', headerName: t('common.id'), width: 80 },
        { field: 'customerName', headerName: t('invoice.customer') },
        { field: 'invoiceId', headerName: t('payment.invoiceId'), renderCell: (row) => `#${row.invoiceId}` },
        { field: 'amount', headerName: t('common.amount'), renderCell: (row) => `$${row.amount?.toLocaleString()}` },
        { field: 'method', headerName: t('payment.method') },
        { field: 'status', headerName: t('common.status'), renderCell: (row) => <StatusBadge status={row.isRefunded ? 'Refunded' : row.status} /> },
        { field: 'createdAt', headerName: t('common.date'), renderCell: (row) => new Date(row.createdAt).toLocaleDateString() },
        {
            field: 'actions', headerName: t('common.actions'), renderCell: (row) => (
                !row.isRefunded && row.status === 'Completed' && (
                    <Button size="small" color="error" startIcon={<Undo />}
                        onClick={(e) => { e.stopPropagation(); setRefundDialog({ open: true, payment: row }); }}>
                        Refund
                    </Button>
                )
            )
        }
    ];

    const fields = [
        {
            name: 'invoiceId', label: t('payment.invoiceId'), type: 'select', required: true,
            options: invoices.map(i => ({
                value: i.id,
                label: `#${i.id} - ${i.customerName} ($${i.totalAmount?.toLocaleString()})`
            }))
        },
        { name: 'amount', label: t('common.amount'), type: 'number', required: true },
        {
            name: 'provider', label: t('payment.method'), type: 'select', required: true,
            options: [
                { value: 'CreditCard', label: 'Credit Card' },
                { value: 'BankTransfer', label: 'Bank Transfer' },
                { value: 'Cash', label: 'Cash' },
                { value: 'PayPal', label: 'PayPal' },
            ]
        },
    ];

    const handleSubmit = async (vals) => {
        await paymentApi.create({
            invoiceId: Number(vals.invoiceId),
            amount: Number(vals.amount),
            idempotencyKey: crypto.randomUUID?.() || Date.now().toString(),
            provider: vals.provider
        });
        showSuccess('Payment logged successfully');
        load();
    };

    return (
        <>
            <DataTable title={t('payment.title')} columns={columns} rows={rows} loading={loading}
                onCreateClick={handleOpenDialog} detailPath="/payments" />

            <FormDialog open={dialogOpen} onClose={() => setDialogOpen(false)} title={t('payment.createTitle')}
                fields={fields} onSubmit={handleSubmit} />

            <Dialog open={refundDialog.open} onClose={() => !refunding && setRefundDialog({ open: false, payment: null })}>
                <DialogTitle>Confirm Refund</DialogTitle>
                <DialogContent>
                    <Typography>
                        Are you sure you want to refund the payment of <b>${refundDialog.payment?.amount?.toLocaleString()}</b>?
                        This will increase the outstanding balance of Invoice #{refundDialog.payment?.invoiceId}.
                    </Typography>
                </DialogContent>
                <DialogActions>
                    <Button onClick={() => setRefundDialog({ open: false, payment: null })} disabled={refunding}>{t('common.cancel')}</Button>
                    <Button onClick={handleRefund} color="error" variant="contained" disabled={refunding}>
                        {refunding ? t('common.loading') : 'Process Refund'}
                    </Button>
                </DialogActions>
            </Dialog>
        </>
    );
}
