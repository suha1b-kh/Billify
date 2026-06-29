import { useState, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import {
    Dialog, DialogTitle, DialogContent, DialogActions, Button, TextField, MenuItem, Box, CircularProgress, Alert,
} from '@mui/material';

export default function FormDialog({ open, onClose, title, fields, onSubmit }) {
    const { t } = useTranslation();
    const [values, setValues] = useState({});
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');

    // Reset values when dialog opens or fields change
    useEffect(() => {
        if (open) {
            setValues(fields.reduce((acc, f) => ({ ...acc, [f.name]: f.defaultValue ?? '' }), {}));
            setError('');
        }
    }, [open, fields]);

    const handleChange = (name, value) => setValues((prev) => ({ ...prev, [name]: value }));

    const handleSubmit = async () => {
        setLoading(true);
        setError('');
        try {
            await onSubmit(values);
            setValues(fields.reduce((acc, f) => ({ ...acc, [f.name]: f.defaultValue ?? '' }), {}));
            onClose();
        } catch (err) {
            setError(err?.description || err?.message || 'Something went wrong');
        } finally {
            setLoading(false);
        }
    };

    return (
        <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth PaperProps={{ sx: { borderRadius: 3 } }}>
            <DialogTitle sx={{ fontWeight: 700 }}>{title}</DialogTitle>
            <DialogContent>
                {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
                <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, mt: 1 }}>
                    {fields.map((field) => (
                        field.type === 'select' ? (
                            <TextField key={field.name} select label={field.label} value={values[field.name] || ''}
                                onChange={(e) => handleChange(field.name, e.target.value)} fullWidth required={field.required}>
                                {field.options?.map((opt) => <MenuItem key={opt.value} value={opt.value}>{opt.label}</MenuItem>)}
                            </TextField>
                        ) : (
                            <TextField key={field.name} label={field.label} type={field.type || 'text'}
                                value={values[field.name] || ''} onChange={(e) => handleChange(field.name, e.target.value)}
                                fullWidth required={field.required} multiline={field.multiline} rows={field.rows}
                                InputLabelProps={field.type === 'date' ? { shrink: true } : undefined} />
                        )
                    ))}
                </Box>
            </DialogContent>
            <DialogActions sx={{ p: 2.5 }}>
                <Button onClick={onClose} disabled={loading}>{t('common.cancel')}</Button>
                <Button variant="contained" onClick={handleSubmit} disabled={loading}>
                    {loading ? <CircularProgress size={20} /> : t('common.save')}
                </Button>
            </DialogActions>
        </Dialog>
    );
}
