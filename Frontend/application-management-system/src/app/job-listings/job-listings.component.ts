import { NgFor } from '@angular/common';
import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { JobService } from '../services/jobService';
import { Job } from '../models/job';

@Component({
  selector: 'app-job-listings',
  imports: [NgFor,RouterModule],
  templateUrl: './job-listings.component.html',
  styleUrl: './job-listings.component.css'
})
export class JobListingsComponent {
  jobs: Job[] = [];

  constructor(private jobService: JobService) {}

  ngOnInit(): void {
    this.loadJobs();
  }

  loadJobs(): void {
    this.jobService.getAllJobs().subscribe({
      next: (data) => {
        this.jobs = data.filter(job => job.isActive);
      },
      error: (err) => {
        console.error('Failed to load jobs', err);
      }
    });
  }
}
