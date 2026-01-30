import { Routes } from '@angular/router';
import { JobApplicationsComponent } from './job-applications/job-applications.component';
import { JobListingsComponent } from './job-listings/job-listings.component';
import { JobPostingFormComponent } from './job-posting-form/job-posting-form.component';
import { JobManagementComponent } from './job-management/job-management.component';
import { DashboardComponent } from './dashboard/dashboard.component';

export const routes: Routes = [
    {path : 'dashboard', component : DashboardComponent},
    { path: 'jobs', component: JobManagementComponent,
    children: [
      { path: '', redirectTo: 'list', pathMatch: 'full' },
      { path: 'list', component: JobListingsComponent }]
    },
    { path : 'jobs/applications', component: JobApplicationsComponent },
    { path : 'addjob' , component : JobPostingFormComponent},
    { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
    { path: '**', redirectTo: 'dashboard' }
];