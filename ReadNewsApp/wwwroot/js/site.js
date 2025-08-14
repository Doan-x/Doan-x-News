const Host = 'https://localhost:7212/'

async function fetchApi(endpoint) {
    try {
        const response = await fetch(`${Host}${endpoint}`);
        if (!response.ok) {
            throw new Error('HTTP status ' + response.status);
        }
        return await response.json();
    } catch (err) {
        console.error('Lỗi lấy dữ liệu:', err);
    }
}
// Hàm tính khoảng thời gian từ ngày đăng tới hiện tại (đơn giản)
function timeSince(publishedAt) {
    const now = new Date();
    const publishedDate = new Date(publishedAt);
    const diffMs = now - publishedDate;
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMins / 60);
    const diffDays = Math.floor(diffHours / 24);

    if (diffDays > 0) return `${diffDays} day(s) ago`;
    if (diffHours > 0) return `${diffHours} hour(s) ago`;
    if (diffMins > 0) return `${diffMins} minute(s) ago`;
    return `Just now`;
}

function formatNumberShort(num) {
    if (num >= 1_000_000_000) {
        return (num / 1_000_000_000).toFixed(1).replace(/\.0$/, '') + 'B';
    }
    if (num >= 1_000_000) {
        return (num / 1_000_000).toFixed(1).replace(/\.0$/, '') + 'M';
    }
    if (num >= 1_000) {
        return (num / 1_000).toFixed(1).replace(/\.0$/, '') + 'K';
    }
    return num.toString();
}
