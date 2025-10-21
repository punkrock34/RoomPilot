import { createApp, type Component } from 'vue';

import SignInPage from './modules/auth/pages/SignInPage.vue';
import SignUpPage from './modules/auth/pages/SignUpPage.vue';

import UsersIndexPage from './modules/users/pages/UsersIndexPage.vue';
import UsersCreatePage from './modules/users/pages/UsersCreatePage.vue';
import UsersDetailsPage from './modules/users/pages/UsersDetailsPage.vue';
import UsersEditPage from './modules/users/pages/UsersEditPage.vue';

const controller = document.body.dataset.controller ?? '';
const action = document.body.dataset.action ?? '';

const vuePages: Record<string, Record<string, Component>> = {
	Auth: {
		SignIn: SignInPage,
		SignUp: SignUpPage,
	},
	Users: {
		Index: UsersIndexPage,
		Create: UsersCreatePage,
		Details: UsersDetailsPage,
		Edit: UsersEditPage,
	},
};

const PageComponent = vuePages[controller]?.[action];

if (PageComponent) {
	createApp(PageComponent).mount('#vue-root');
} else {
	console.warn(`[Vue] No page found for controller=${controller} action=${action}`);
}
