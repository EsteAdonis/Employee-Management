import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Header } from './pages/header/header';
import { Dashboard } from './pages/dashboard/dashboard';
import { EmployeeForm } from './pages/employee-form/employee-form';
import { EmployeeList } from './pages/employee-list/employee-list';
import { Deparment } from './pages/deparment/deparment';
import { Designation } from './pages/designation/designation';

export const routes: Routes = [
	{ path: '', redirectTo: 'login', pathMatch: 'full'},
	{ path: 'login', component: Login	},
	{ path: '', component: Header, children: [
		{ path: 'dashboard', component: Dashboard },
		{ path: 'new-employee', component: EmployeeForm },
		{ path: 'employee-list', component: EmployeeList },
		{ path: 'department', component: Deparment },
		{ path: 'designation', component: Designation },
	]}
];
