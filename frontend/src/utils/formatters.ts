export function formatDate(iso: string | Date): string {
	const date = typeof iso === 'string' ? new Date(iso) : iso;
	return date.toLocaleString();
}

export function formatCurrency(value: number, currency = 'EUR'): string {
	return new Intl.NumberFormat('en-US', {
		style: 'currency',
		currency,
	}).format(value);
}
