import { DialogMessageService } from './../../../../shared/dialog-message/dialog-message.service';
import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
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
  selector: 'app-form',
  templateUrl: './App-form.component.html',
  styleUrls: ['./App-form.component.scss'],
  standalone: false
})
export class AppFormComponent implements OnInit {

  mainForm : FormGroup;
  id : Number = 0;
  costCenterList: CostCenter[] = [];
  databaseList: Database[] = [];
  statusMap = [
    { label: 'INATIVO', value: 0 },
    { label: 'ATIVO', value: 1 },
    { label: 'BLOQUEADO', value: 2 }
  ];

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
        Status: [1],
        IdCostCenter: [0],
        IdDatabase: [0],
        CostCenter: [null],
        Database: [null],
        InstallationLocation: [null],
        SupportEmail: this.fb.array([])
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
        const emails = x.SupportEmail ?? [];

        this.mainForm.patchValue({
          Id: x.Id,
          IdCostCenter: x.IdCostCenter,
          IdDatabase: x.IdDatabase,
          Name: x.Name,
          Code: x.Code,
          Status: x.Status,
          InstallationLocation: x.InstallationLocation,
          SupportEmail: x.SupportEmail,
          CostCenter: x.CostCenter,
          Database: x.Database
        })
        const emailArray = this.mainForm.get('SupportEmail') as FormArray;
        emailArray.clear();

        emails.forEach((e: any) => {
          emailArray.push(this.fb.group({
            Id: [e.Id],
            Email: [e.Email, Validators.email]
          }));
        });
      });
    }
  }

  get supportEmails(): FormArray {
    return this.mainForm.get('SupportEmail') as FormArray;
  }

  displayDatabaseName(database: any): string {
    return database ? database.DatabaseName : '';
  }

  displayCostCenterName(costCenter: any): string {
    return costCenter ? costCenter.CostCenterCode : '';
  }

  displayStatusName = (value: number | string | null): string => {
    const numValue = typeof value === 'string' ? parseInt(value, 10) : value;
    const found = this.statusMap.find(s => s.value === numValue);
    return found ? found.label : '';
  };

  onSubmit(){
    this.mainForm.get('CostCenter')?.setValue(null);
    this.mainForm.get('Database')?.setValue(null);
    this.post();
  }

  private post(){
    var item =  this.mainForm.value;
    this.AppEndpoint.post(item).pipe(catchError((error : any) => {
      this.dialogMessageService.openErrorDialog();
      return throwError(() => error);
    }))
    .subscribe(x => {
      this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => this.route.navigate(['/app']));
    });
  }
  
  private createSupportEmail(email?: any): FormGroup {
    return this.fb.group({
      Id: [email?.Id || 0],
      Email: [email?.Email || '', Validators.email]
    });
  }

  addSupportEmail() {
    this.supportEmails.push(this.createSupportEmail());
  }

  removeSupportEmail(index: number) {
    this.supportEmails.removeAt(index);
  }

  onDatabaseSelected(database: any) {
    if (database) {
      this.mainForm.get('Database')?.setValue(database);
      this.mainForm.get('IdDatabase')?.setValue(database.Id);
    }
  }

  onCostCenterSelected(CostCenter: any) {
    if (CostCenter) {
      this.mainForm.get('CostCenter')?.setValue(CostCenter);
      this.mainForm.get('IdCostCenter')?.setValue(CostCenter.Id);
    }
  }
}
