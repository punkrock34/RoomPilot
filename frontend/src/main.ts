import { createApp, type Component } from 'vue';
import SignInPage from './pages/auth/SignInPage.vue';
import SignUpPage from './pages/auth/SignUpPage.vue';
import UsersPage from './pages/UsersPage.vue';
import RoomsPage from './pages/RoomsPage.vue';
import BookingsPage from './pages/BookingsPage.vue';

const controller = document.body.dataset.controller;
const action = document.body.dataset.action;

const vuePages: Record<string, Record<string, Component>> = {
	Auth: {
		SignIn: SignInPage,
		SignUp: SignUpPage,
	},
	Users: { Index: UsersPage },
	Rooms: { Index: RoomsPage },
	Bookings: { Index: BookingsPage },
};

const PageComponent = vuePages[controller ?? '']?.[action ?? ''];
if (PageComponent) {
	createApp(PageComponent).mount('#vue-root');
}
