export const ApiConfig = {
	baseUrl: '/api',
	defaultHeaders: {
		'Content-Type': 'application/json',
	},
};

export function buildUrl(path: string): string {
	return `${ApiConfig.baseUrl}${path.startsWith('/') ? path : '/' + path}`;
}
