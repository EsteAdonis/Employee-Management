import { Routes } from '@angular/router';
import { Login } from './pages/login/login';

export const routes: Routes = [
	{ path: '', redirectTo: 'login', pathMatch: 'full'},
	{
		path: 'login',
		component: Login,
	},
	{
		path: '',
		loadComponent: () => import('./pages/header/header').then(module => module.Header),
		children: [
			{ path: 'dashboard', loadComponent: () => import('./pages/dashboard/dashboard').then(module => module.Dashboard) },
			{ path: 'new-employee', loadComponent: () => import('./pages/employee-form/employee-form').then(module => module.EmployeeForm) },
			{ path: 'employee-list', loadComponent: () => import('./pages/employee-list/employee-list').then(module => module.EmployeeList) },
			{ path: 'department', loadComponent: () => import('./pages/deparment/deparment').then(module => module.Deparment) },
			{ path: 'designation', loadComponent: () => import('./pages/designation/designation').then(module => module.Designation) },
	]}
];
