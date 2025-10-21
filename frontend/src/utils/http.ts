export async function handleApiResponse<T = unknown>(res: Response): Promise<T> {
	if (res.ok) {
		try {
			return (await res.json()) as T;
		} catch {
			// If empty response (204 No Content), return null instead of crashing
			return null as T;
		}
	}

	let errorMsg = 'Unexpected server error.';
	try {
		const body = await res.json();
		if (body?.message) errorMsg = body.message;
		else if (body?.detail) errorMsg = body.detail;
		else if (typeof body === 'string') errorMsg = body;
	} catch {
		errorMsg = res.statusText || 'Server error';
	}

	throw new Error(errorMsg);
}
