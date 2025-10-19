<template>
	<BasePage title="Sign In" :loading="false" :error="error">
		<div class="container py-5">
			<div class="card mx-auto" style="max-width: 400px">
				<div class="card-body">
					<form @submit.prevent="login">
						<div class="mb-3">
							<label>Email</label>
							<input v-model="email" type="email" class="form-control" required />
						</div>
						<div class="mb-3">
							<label>Password</label>
							<input
								v-model="password"
								type="password"
								class="form-control"
								required
							/>
						</div>

						<div class="form-check mb-3">
							<input
								v-model="remember"
								type="checkbox"
								class="form-check-input"
								id="rememberCheck"
							/>
							<label for="rememberCheck" class="form-check-label">Remember me</label>
						</div>

						<button type="submit" class="btn btn-primary w-100" :disabled="loading">
							{{ loading ? 'Signing in...' : 'Sign In' }}
						</button>
					</form>

					<hr class="my-4" />

					<p class="text-center mb-0">
						Don’t have an account?
						<a href="/signup" class="fw-semibold text-decoration-none">Sign Up</a>
					</p>
				</div>
			</div>
		</div>
	</BasePage>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import BasePage from '../../components/layout/BasePage.vue';
import { handleApiResponse } from '../../logic/http';
import { getErrorMessage } from '../../logic/errors';

const email = ref('');
const password = ref('');
const remember = ref(false);
const loading = ref(false);
const error = ref('');

async function login() {
	loading.value = true;
	error.value = '';

	try {
		const res = await fetch('/api/auth/login', {
			method: 'POST',
			headers: { 'Content-Type': 'application/json' },
			body: JSON.stringify({
				email: email.value,
				password: password.value,
				remember: remember.value,
			}),
		});
		await handleApiResponse(res);
		globalThis.window.location.href = '/';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}
</script>
