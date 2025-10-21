<template>
	<BasePage title="Sign In" :loading="loading" :error="error">
		<div class="card mx-auto" style="max-width: 400px">
			<div class="card-body">
				<form @submit.prevent="onSubmit">
					<div class="mb-3">
						<label for="email" class="form-label fw-semibold">Email</label>
						<input
							id="email"
							v-model="email"
							type="email"
							class="form-control"
							placeholder="you@example.com"
							required
						/>
					</div>

					<div class="mb-3">
						<label for="password" class="form-label fw-semibold">Password</label>
						<input
							id="password"
							v-model="password"
							type="password"
							class="form-control"
							placeholder="••••••••"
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
	</BasePage>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import { handleApiResponse } from '../../../utils/http';
import { getErrorMessage } from '../../../utils/errors';

const email = ref('');
const password = ref('');
const remember = ref(false);
const loading = ref(false);
const error = ref('');

async function onSubmit() {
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
	} catch (err) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}
</script>
