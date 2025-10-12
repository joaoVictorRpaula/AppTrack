import { DialogMessageService } from './../../../../shared/dialog-message/dialog-message.service';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AppEndpoint } from '../../../../domain/app/app-endpoint';
import { SharedModule } from '../../../../shared/shared.module';
import { CostCenterEndpoint } from '../../../../domain/cost-center/cost-center-endpoint';
import { CostCenter } from '../../../../domain/cost-center/cost-center';
import { Database } from '../../../../domain/database/database';
import { DatabaseEndpoint } from '../../../../domain/database/database-endpoint';

@Component({
  selector: 'costcenter-form',
  templateUrl: './costcenter-form.component.html',
  styleUrls: ['./costcenter-form.component.scss'],
  standalone: false
})
export class CostCenterFormComponent implements OnInit {

  mainForm : FormGroup;
  id : Number = 0;

  constructor(
    private dialog : MatDialog,
    private route : Router,
    private CostCenterEndpoint : CostCenterEndpoint,
    private fb: FormBuilder,
    private activeRoute: ActivatedRoute,
    private dialogMessageService : DialogMessageService) 
    {
      this.mainForm = this.fb.group({
        Id: [0, Validators.required],
        CostCenterCode: ['', Validators.required]
      })
      this.activeRoute.queryParams.subscribe(params => {
        this.id = params['id'];
    });
    }

  ngOnInit() {
    if (this.id != 0 && this.id !== undefined)
    {
      this.CostCenterEndpoint.getById(this.id).pipe(catchError((error : any) => {
        this.dialogMessageService.openErrorDialog(`Error to find the CostCenter with id ${this.id}`);
        return throwError(() => error);
      }))
      .subscribe(x => {
        console.log("x", x)
        this.mainForm.patchValue({
          Id: x.Id,
          CostCenterCode: x.CostCenterCode,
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
    this.CostCenterEndpoint.post(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/costcenter']));
    });
  }

  private put(){
    var item =  this.mainForm.value;
    this.CostCenterEndpoint.put(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/costcenter']));
    });
  }
}
