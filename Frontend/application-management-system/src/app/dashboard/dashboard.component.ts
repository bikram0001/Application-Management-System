import { Component, OnInit } from '@angular/core';
import { NgFor, NgClass } from '@angular/common';
import { JobService } from '../services/jobService';
import { JobWithApplicationCount } from '../models/jobWithApplicationCount';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [NgFor, NgClass],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {

  jobs: JobWithApplicationCount[] = [];

  constructor(private jobService: JobService) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.jobService.getJobsWithApplicationCount().subscribe({
      next: (data) => {
        this.jobs = data.filter(job => job.isActive);
      },
      error: (err) => {
        console.error('Failed to load dashboard jobs', err);
      }
    });
  }
}
