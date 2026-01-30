import { environment } from '../environments/environment';

const baseUrl = environment.baseUrl;

export const apiEndpoints = {

  jobs: `${baseUrl}/api/Job/jobs`,
  jobsWithApplicationCount: `${baseUrl}/api/Job/with-application-count`,
  addJob: `${baseUrl}/api/Job`,
  applicationsByJobId: (jobId: number) =>`${baseUrl}/api/Application/job/${jobId}`,
  applicationsByJobIdStatus: (jobId : number,statusId: number) =>`${baseUrl}/api/Application/jobId/${jobId}/status/${statusId}`,
  updateApplication :  `${baseUrl}/api/Application`
};