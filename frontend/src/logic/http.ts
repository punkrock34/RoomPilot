export async function handleApiResponse(res: Response) {
	if (res.ok) {
		try {
			return await res.json();
		} catch {
			return null;
		}
	}

	let errorMsg = 'Unexpected server error.';
	try {
		const body = await res.json();
		if (body?.message) errorMsg = body.message;
		else if (body?.detail) errorMsg = body.detail;
	} catch {
		errorMsg = res.statusText || 'Server error';
	}

	throw new Error(errorMsg);
}
