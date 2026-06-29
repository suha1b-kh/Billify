import { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { Box, Paper, Typography, Table, TableHead, TableRow, TableCell, TableBody, Divider, Grid } from '@mui/material';
import DetailPage from '../../components/DetailPage';
import StatusBadge from '../../components/StatusBadge';
import { invoiceApi } from '../../api/client';

export default function InvoiceDetail() {
    const { id } = useParams();
    const { t } = useTranslation();
    const [data, setData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        invoiceApi.getById(id).then((res) => setData(res.body)).catch(console.error).finally(() => setLoading(false));
    }, [id]);

    return (
        <Box>
            <DetailPage title={`${t('invoice.invoiceNumber')} ${data?.invoiceNumber || ''}`} loading={loading} backPath="/invoices"
                badge={data && <StatusBadge status={data.status} />}
                fields={data ? [
                    { label: t('common.id'), value: `#${data.id}` },
                    { label: t('invoice.customer'), value: data.customerName },
                    { label: t('invoice.issuedDate'), value: new Date(data.issuedDate).toLocaleDateString() },
                    { label: t('invoice.dueDate'), value: new Date(data.dueDate).toLocaleDateString() },
                    { label: t('invoice.totalAmount'), value: `$${data.totalAmount?.toLocaleString()}` },
                    { label: t('invoice.taxAmount'), value: `$${data.taxAmount?.toLocaleString()}` },
                ] : []} />

            <Grid container spacing={3} sx={{ mt: 1 }}>
                <Grid item xs={12} md={8}>
                    {data?.lines?.length > 0 && (
                        <Paper elevation={0} sx={{ p: 3 }}>
                            <Typography variant="h6" fontWeight={600} sx={{ mb: 2 }}>{t('invoice.lines')}</Typography>
                            <Table size="small">
                                <TableHead>
                                    <TableRow>
                                        <TableCell>{t('common.name')}</TableCell>
                                        <TableCell align="right">Qty</TableCell>
                                        <TableCell align="right">{t('service.unitPrice')}</TableCell>
                                        <TableCell align="right">{t('common.total')}</TableCell>
                                    </TableRow>
                                </TableHead>
                                <TableBody>
                                    {data.lines.map((line) => (
                                        <TableRow key={line.id}>
                                            <TableCell>{line.serviceName}</TableCell>
                                            <TableCell align="right">{line.quantity}</TableCell>
                                            <TableCell align="right">${line.unitPrice}</TableCell>
                                            <TableCell align="right" sx={{ fontWeight: 600 }}>${line.lineTotal?.toLocaleString()}</TableCell>
                                        </TableRow>
                                    ))}
                                </TableBody>
                            </Table>
                        </Paper>
                    )}

                    {data?.payments?.length > 0 && (
                        <Paper elevation={0} sx={{ p: 3, mt: 3 }}>
                            <Typography variant="h6" fontWeight={600} sx={{ mb: 2 }}>{t('payment.title')}</Typography>
                            <Table size="small">
                                <TableHead>
                                    <TableRow>
                                        <TableCell>{t('common.date')}</TableCell>
                                        <TableCell>{t('payment.method')}</TableCell>
                                        <TableCell align="right">{t('common.amount')}</TableCell>
                                        <TableCell>{t('common.status')}</TableCell>
                                    </TableRow>
                                </TableHead>
                                <TableBody>
                                    {data.payments.map((p) => (
                                        <TableRow key={p.id}>
                                            <TableCell>{new Date(p.createdAt).toLocaleDateString()}</TableCell>
                                            <TableCell>{p.method}</TableCell>
                                            <TableCell align="right">
                                                <Box>
                                                    <Typography variant="body2" sx={{ fontWeight: 600 }}>${p.amount?.toLocaleString()}</Typography>
                                                    {p.isRefunded && (
                                                        <Typography variant="caption" color="error" sx={{ display: 'block' }}>
                                                            Refunded: ${p.refundAmount?.toLocaleString()}
                                                        </Typography>
                                                    )}
                                                </Box>
                                            </TableCell>
                                            <TableCell><StatusBadge status={p.isRefunded ? 'Refunded' : p.status} /></TableCell>
                                        </TableRow>
                                    ))}
                                </TableBody>
                            </Table>
                        </Paper>
                    )}
                </Grid>

                <Grid item xs={12} md={4}>
                    <Paper elevation={0} sx={{ p: 3, bgcolor: 'background.default', border: '1px border', borderColor: 'divider' }}>
                        <Typography variant="h6" fontWeight={600} sx={{ mb: 3 }}>Payment Summary</Typography>
                        <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 2 }}>
                            <Typography color="text.secondary">Total Invoiced</Typography>
                            <Typography fontWeight={600}>${data?.totalAmount?.toLocaleString()}</Typography>
                        </Box>
                        <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 2 }}>
                            <Typography color="text.secondary">Total Paid</Typography>
                            <Typography color="success.main" fontWeight={600}>${data?.totalPaid?.toLocaleString()}</Typography>
                        </Box>
                        <Divider sx={{ my: 2 }} />
                        <Box sx={{ display: 'flex', justifyContent: 'space-between' }}>
                            <Typography variant="h6" fontWeight={700}>Remaining</Typography>
                            <Typography variant="h6" fontWeight={700} color={data?.remainingAmount > 0 ? 'error.main' : 'success.main'}>
                                ${data?.remainingAmount?.toLocaleString()}
                            </Typography>
                        </Box>
                    </Paper>
                </Grid>
            </Grid>
        </Box>
    );
}
