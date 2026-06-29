import { Chip } from '@mui/material';

const statusMap = {
    Active: { color: 'success', label: 'Active' },
    Paid: { color: 'success', label: 'Paid' },
    Completed: { color: 'success', label: 'Completed' },
    Issued: { color: 'info', label: 'Issued' },
    Pending: { color: 'warning', label: 'Pending' },
    Overdue: { color: 'error', label: 'Overdue' },
    Cancelled: { color: 'default', label: 'Cancelled' },
    Suspended: { color: 'error', label: 'Suspended' },
    Expired: { color: 'default', label: 'Expired' },
    Refunded: { color: 'error', label: 'Refunded' },
};

export default function StatusBadge({ status }) {
    const s = statusMap[status] || { color: 'default', label: status };
    return <Chip label={s.label} color={s.color} size="small" variant="filled" />;
}
