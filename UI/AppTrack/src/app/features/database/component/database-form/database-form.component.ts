import { DialogMessageService } from './../../../../shared/dialog-message/dialog-message.service';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { DatabaseEndpoint } from '../../../../domain/database/database-endpoint';

@Component({
  selector: 'database-form',
  templateUrl: './database-form.component.html',
  styleUrls: ['./database-form.component.scss'],
  standalone: false
})
export class DatabaseFormComponent implements OnInit {

  mainForm : FormGroup;
  id : Number = 0;

  constructor(
    private dialog : MatDialog,
    private route : Router,
    private DatabaseEndpoint : DatabaseEndpoint,
    private fb: FormBuilder,
    private activeRoute: ActivatedRoute,
    private dialogMessageService : DialogMessageService) 
    {
      this.mainForm = this.fb.group({
        Id: [0, Validators.required],
        DatabaseName: ['', Validators.required]
      })
      this.activeRoute.queryParams.subscribe(params => {
        this.id = params['id'];
    });
    }

  ngOnInit() {
    if (this.id != 0 && this.id !== undefined)
    {
      this.DatabaseEndpoint.getById(this.id).pipe(catchError((error : any) => {
        this.dialogMessageService.openErrorDialog(`Error to find Database with id ${this.id}`);
        return throwError(() => error);
      }))
      .subscribe(x => {
        this.mainForm.patchValue({
          Id: x.Id,
          DatabaseName: x.DatabaseName,
        })
      });
    }
  }

  onSubmit(){
    if (this.id == 0 || this.id == undefined)
    {
      this.post();
    }
    else{
      this.put();
    }
  }

  private post(){
    var item =  this.mainForm.value;
    this.DatabaseEndpoint.post(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/database']));
    });
  }

    private put(){
    var item =  this.mainForm.value;
    this.DatabaseEndpoint.put(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/database']));
    });
  }
}
