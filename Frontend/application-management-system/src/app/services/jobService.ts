import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { apiEndpoints } from '../constants/apiEndPoints';
import { Job } from '../models/job';
import { JobWithApplicationCount } from '../models/jobWithApplicationCount';
import { CreateJob } from '../models/createJob';


@Injectable({
  providedIn: 'root'
})
export class JobService {

  constructor(private http: HttpClient) {}

  getAllJobs(): Observable<Job[]> {
    return this.http.get<Job[]>(apiEndpoints.jobs);
  }

  getJobsWithApplicationCount(): Observable<JobWithApplicationCount[]> {
    return this.http.get<JobWithApplicationCount[]>(
      apiEndpoints.jobsWithApplicationCount
    );
  }

  addJob(job: CreateJob): Observable<void> {
    return this.http.post<void>(apiEndpoints.addJob, job);
  }
}