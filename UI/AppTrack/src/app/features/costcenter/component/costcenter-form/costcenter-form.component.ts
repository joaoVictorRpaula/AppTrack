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
  costCenterList: CostCenter[] = [];
  databaseList: Database[] = [];

  constructor(
    private dialog : MatDialog,
    private route : Router,
    private AppEndpoint : AppEndpoint,
    private costCenterEndpoint : CostCenterEndpoint,
    private databaseEndpoint : DatabaseEndpoint,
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
        Database: [null],
        InstallationLocation: [null]
      })
      this.activeRoute.queryParams.subscribe(params => {
        this.id = params['id'];
    });
    }

  ngOnInit() {
    this.costCenterEndpoint.get().subscribe(x => {
      this.costCenterList = x.value
    }
    )
    this.databaseEndpoint.get().subscribe(d => 
      this.databaseList = d.value
    )
    if (this.id != 0 && this.id !== undefined)
    {
      this.AppEndpoint.getById(this.id).pipe(catchError((error : any) => {
        this.dialogMessageService.openErrorDialog(`Erro ao buscar App id ${this.id}`);
        return throwError(() => error);
      }))
      .subscribe(x => {
        this.mainForm.patchValue({
          id: x.Id,
          name: x.Name,
          code: x.Code,
          status: x.Status,
          installationLocation: x.InstallationLocation,
          supportEmail: x.SupportEmail,
          costCenter: x.CostCenter,
          database: x.Database
        })
      });
    }
  }

  onSubmit(){
    this.post();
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
}
