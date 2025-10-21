/// Gives access to environment variables defined in Vite, withous the below line, TypeScript would complain about `import.meta.env` not being defined.
/// <reference types="vite/client" />

export const Env = {
	isDev: import.meta.env.DEV,
	isProd: import.meta.env.PROD,
	appVersion: import.meta.env.VITE_APP_VERSION ?? 'dev',
};
