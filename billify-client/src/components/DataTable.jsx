import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import {
    Table, TableBody, TableCell, TableContainer, TableHead, TableRow,
    Paper, TextField, Box, Typography, Button, InputAdornment, TablePagination, CircularProgress,
} from '@mui/material';
import { Search, Add } from '@mui/icons-material';

export default function DataTable({ title, columns, rows, loading, onCreateClick, detailPath }) {
    const { t } = useTranslation();
    const navigate = useNavigate();
    const [search, setSearch] = useState('');
    const [page, setPage] = useState(0);
    const [rowsPerPage, setRowsPerPage] = useState(10);

    const filtered = rows.filter((row) =>
        columns.some((col) => String(row[col.field] ?? '').toLowerCase().includes(search.toLowerCase()))
    );

    const paginated = filtered.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage);

    return (
        <Box>
            <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3, flexWrap: 'wrap', gap: 2 }}>
                <Typography variant="h5" fontWeight={700}>{title}</Typography>
                <Box sx={{ display: 'flex', gap: 2, alignItems: 'center' }}>
                    <TextField size="small" placeholder={t('common.search')} value={search} onChange={(e) => { setSearch(e.target.value); setPage(0); }}
                        InputProps={{ startAdornment: <InputAdornment position="start"><Search fontSize="small" /></InputAdornment> }}
                        sx={{ width: 250 }} />
                    {onCreateClick && (
                        <Button variant="contained" startIcon={<Add />} onClick={onCreateClick}>
                            {t('common.create')}
                        </Button>
                    )}
                </Box>
            </Box>

            <TableContainer component={Paper} elevation={0}>
                {loading ? (
                    <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}><CircularProgress /></Box>
                ) : paginated.length === 0 ? (
                    <Box sx={{ textAlign: 'center', py: 6 }}><Typography color="text.secondary">{t('common.noData')}</Typography></Box>
                ) : (
                    <>
                        <Table>
                            <TableHead>
                                <TableRow>
                                    {columns.map((col) => (
                                        <TableCell key={col.field} sx={{ width: col.width }}>{col.headerName}</TableCell>
                                    ))}
                                </TableRow>
                            </TableHead>
                            <TableBody>
                                {paginated.map((row) => (
                                    <TableRow key={row.id} hover sx={{ cursor: detailPath ? 'pointer' : 'default', '&:last-child td': { borderBottom: 0 } }}
                                        onClick={() => detailPath && navigate(`${detailPath}/${row.id}`)}>
                                        {columns.map((col) => (
                                            <TableCell key={col.field}>
                                                {col.renderCell ? col.renderCell(row) : row[col.field]}
                                            </TableCell>
                                        ))}
                                    </TableRow>
                                ))}
                            </TableBody>
                        </Table>
                        <TablePagination component="div" count={filtered.length} page={page} onPageChange={(_, p) => setPage(p)}
                            rowsPerPage={rowsPerPage} onRowsPerPageChange={(e) => { setRowsPerPage(parseInt(e.target.value)); setPage(0); }} />
                    </>
                )}
            </TableContainer>
        </Box>
    );
}
