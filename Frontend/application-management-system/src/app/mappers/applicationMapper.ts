import { Application } from '../models/application';
import { ApplicationUI } from '../models/applicationUI';

export class ApplicationMapper {
  static mapToApplicationUI(app: Application): ApplicationUI {
    return {
      applicationId: app.applicationId,
      applicantName: app.applicantName,
      email: app.email,
      statusId: app.statusId,
      statusName: app.statusName as 'UnderReview' | 'Selected' | 'Rejected',
      checked: false
    };
  }
}
