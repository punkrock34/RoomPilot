<template>
	<BasePage title="Create Account" :loading="loading" :error="error">
		<div class="card mx-auto" style="max-width: 400px">
			<div class="card-body">
				<form @submit.prevent="onSubmit">
					<div class="mb-3">
						<label for="name" class="form-label fw-semibold">Name</label>
						<input
							id="name"
							v-model="name"
							type="text"
							class="form-control"
							placeholder="John Doe"
							required
						/>
					</div>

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
import BasePage from '../../../ui/layout/BasePage.vue';
import { handleApiResponse } from '../../../utils/http';
import { getErrorMessage } from '../../../utils/errors';

const name = ref('');
const email = ref('');
const password = ref('');
const loading = ref(false);
const error = ref('');

async function onSubmit() {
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
	} catch (err) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}
</script>
