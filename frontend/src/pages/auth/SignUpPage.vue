<template>
	<BasePage title="Create Account" :loading="loading" :error="error">
		<div class="card mx-auto" style="max-width: 400px">
			<div class="card-body">
				<form @submit.prevent="register">
					<div class="mb-3">
						<label>Name</label>
						<input v-model="name" type="text" class="form-control" required />
					</div>

					<div class="mb-3">
						<label>Email</label>
						<input v-model="email" type="email" class="form-control" required />
					</div>

					<div class="mb-3">
						<label>Password</label>
						<input v-model="password" type="password" class="form-control" required />
					</div>

					<button type="submit" class="btn btn-success w-100" :disabled="loading">
						{{ loading ? 'Creating...' : 'Sign Up' }}
					</button>
				</form>

				<hr class="my-4" />

				<p class="text-center mb-0">
					Already have an account?
					<a href="/signin" class="fw-semibold text-decoration-none">Sign In</a>
				</p>
			</div>
		</div>
	</BasePage>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import BasePage from '../../components/layout/BasePage.vue';
import { handleApiResponse } from '../../logic/http';
import { getErrorMessage } from '../../logic/errors';

const name = ref('');
const email = ref('');
const password = ref('');
const loading = ref(false);
const error = ref('');

async function register() {
	loading.value = true;
	error.value = '';

	try {
		const res = await fetch('/api/auth/register', {
			method: 'POST',
			headers: { 'Content-Type': 'application/json' },
			body: JSON.stringify({
				name: name.value,
				email: email.value,
				password: password.value,
			}),
		});

		await handleApiResponse(res);
		globalThis.window.location.href = '/signin';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}
</script>
