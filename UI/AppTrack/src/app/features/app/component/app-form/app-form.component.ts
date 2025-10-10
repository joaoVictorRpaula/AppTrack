import { DialogMessageService } from './../../../../shared/dialog-message/dialog-message.service';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AppEndpoint } from '../../../../domain/app/app-endpoint';
import { SharedModule } from '../../../../shared/shared.module';

@Component({
  selector: 'app-form',
  templateUrl: './App-form.component.html',
  styleUrls: ['./App-form.component.scss'],
  standalone: false
})
export class AppFormComponent implements OnInit {

  mainForm : FormGroup;
  id : Number = 0;

  constructor(
    private dialog : MatDialog,
    private route : Router,
    private AppEndpoint : AppEndpoint,
    private fb: FormBuilder,
    private activeRoute: ActivatedRoute,
    private dialogMessageService : DialogMessageService) 
    {
      this.mainForm = this.fb.group({
        Id: [0, Validators.required],
        Name: ['', Validators.required],
        Code: [''],
        Status: [0],
        IdCostCenter: [0],
        IdDatabase: [0],
        SupportEmail: [null],
        CostCenter: [null],
        Database: [null]
      })
      this.activeRoute.queryParams.subscribe(params => {
        this.id = params['id'];
    });
    }

  ngOnInit() {
    if (this.id != 0 && this.id !== undefined)
    {
      this.AppEndpoint.getById(this.id).pipe(catchError((error : any) => {
        this.dialogMessageService.openErrorDialog(`Erro ao buscar App id ${this.id}`);
        return throwError(() => error);
      }))
      .subscribe(x => {
        this.mainForm.patchValue({
          id: x.id,
          name: x.name,
          code: x.code,
          status: x.status,
          installationLocation: x.installationLocation,
          supportEmail: x.supportEmail,
          costCenter: x.costCenter,
          database: x.database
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
    this.AppEndpoint.post(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/App']));
    });
  }

  private put(){
    var item =  this.mainForm.value;
    this.AppEndpoint.put(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/App']));
    });
  }
}
