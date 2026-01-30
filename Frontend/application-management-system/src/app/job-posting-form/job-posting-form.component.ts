import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
  AbstractControl
} from '@angular/forms';
import { JobService } from '../services/jobService';
import { CreateJob } from '../models/createJob';

@Component({
  selector: 'app-job-posting-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './job-posting-form.component.html',
  styleUrls: ['./job-posting-form.component.css']
})
export class JobPostingFormComponent implements OnInit {

  jobForm!: FormGroup;
  submitted = false;

  constructor(private formBuilder: FormBuilder,private jobService: JobService) {}

  ngOnInit(): void {
    this.jobForm = this.formBuilder.group({
      title: ['', Validators.required],
      description: [''],
      location: ['', Validators.required],
      experience: [''],
      department: [''],
      skills: ['']
    });
  }

  isInvalid(controlName: string): boolean {
    const control: AbstractControl | null = this.jobForm.get(controlName);
    return !!(
      control &&
      control.invalid &&
      (control.touched || this.submitted)
    );
  }

  hasError(controlName: string, errorName: string): boolean {
    const control = this.jobForm.get(controlName);
    return !!(
      control &&
      control.errors &&
      control.errors[errorName] &&
      (control.touched || this.submitted)
    );
  }

  saveJobPosting() {
    this.submitted = true;
    if (this.jobForm.invalid) {
      this.jobForm.markAllAsTouched();
      return;
    }

    const job: CreateJob = {
      title: this.jobForm.value.title,
      description: this.jobForm.value.description,
      department: this.jobForm.value.department,
      location: this.jobForm.value.location,
      experience: this.jobForm.value.experience,
      skills: this.jobForm.value.skills,
      isActive: true
    };
    this.jobService.addJob(job).subscribe({
      next: () => {
        console.log('Job saved successfully');
        this.jobForm.reset();
        this.submitted = false;
      },
      error: (err) => {
        console.error('Error saving job', err);
      }
    });

  }

  cancel() {
    this.jobForm.reset();
    this.submitted = false;
  }
}
