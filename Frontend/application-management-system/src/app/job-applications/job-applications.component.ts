import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';

import { ApplicationService } from '../services/applicationService';
import { Application } from '../models/application';
import { ApplicationUI } from '../models/applicationUI';
import { ApplicationMapper } from '../mappers/applicationMapper';
import { ApplicationStatus } from '../enums/applicationStatus';


type FilterTab = 'ALL' | keyof typeof ApplicationStatus;

@Component({
  selector: 'app-job-applications',
  imports: [CommonModule, FormsModule],
  templateUrl: './job-applications.component.html',
  styleUrl: './job-applications.component.css'
})
export class JobApplicationsComponent implements OnInit {

  selectedTab: FilterTab = 'ALL';
  applications: ApplicationUI[] = [];
  jobId!: number;

  ApplicationStatus = ApplicationStatus;

  constructor(
    private applicationService: ApplicationService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    const jobIdParam = this.route.snapshot.queryParamMap.get('jobId');
    this.jobId = Number(jobIdParam);
    this.fetchApplicationsByJobId(this.jobId);
  }

  fetchApplicationsByJobId(jobId: number): void {
    this.applicationService.getApplicationsByJobId(jobId).subscribe({
      next: (data: Application[]) => {
        this.applications = data.map(ApplicationMapper.mapToApplicationUI);
      },
      error: err => console.error('Error fetching applications', err)
    });
  }

  fetchApplicationsByStatus(statusId: number): void {
    this.applicationService
      .getApplicationsByJobIdStatus(this.jobId, statusId)
      .subscribe({
        next: (data: Application[]) => {
          this.applications = data.map(ApplicationMapper.mapToApplicationUI);
        },
        error: err => console.error('Error fetching applications by status', err)
      });
  }

  onTabChange(tab: FilterTab): void {
    this.selectedTab = tab;

    if (tab === 'ALL') {
      this.fetchApplicationsByJobId(this.jobId);
    } else {
      const statusId = ApplicationStatus[tab];
      this.fetchApplicationsByStatus(statusId);
    }
  }

  toggleSelectAll(event: Event): void {
    const isChecked = (event.target as HTMLInputElement).checked;
    this.applications.forEach(app => (app.checked = isChecked));
  }

  updateApplicationStatus(status: ApplicationStatus): void {
    const selectedApps = this.applications.filter(app => app.checked);
    if (selectedApps.length === 0) return;
    let completed : number = 0;
    const total : number = selectedApps.length;
    selectedApps.forEach(app => {
      this.applicationService
        .updateApplication(app.applicationId, this.jobId, status)
        .subscribe({
          next: () => {
            completed++;
            if (completed === total) {
              this.onTabChange(this.selectedTab);
            }
          },
          error: err =>
            console.error(`Error updating application ${app.applicationId}`, err)
        });
    });
  }
}
