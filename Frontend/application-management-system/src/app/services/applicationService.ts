import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { apiEndpoints } from '../constants/apiEndPoints';
import { Application } from '../models/application';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  constructor(private http: HttpClient) {}

  getApplicationsByJobId(jobId: number): Observable<Application[]> {
    return this.http.get<Application[]>(
      apiEndpoints.applicationsByJobId(jobId)
    );
  }

  getApplicationsByJobIdStatus(jobId: number, statusId: number): Observable<Application[]> {
    return this.http.get<Application[]>(
      apiEndpoints.applicationsByJobIdStatus(jobId,statusId)
    );
  }

  updateApplication(applicationId: number,jobId: number,statusId: number) {
    return this.http.put<void>(apiEndpoints.updateApplication,{applicationId,jobId,statusId});
  }
}