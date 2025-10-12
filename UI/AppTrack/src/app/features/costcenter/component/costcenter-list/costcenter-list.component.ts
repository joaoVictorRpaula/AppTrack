import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { DialogMessageService } from '../../../../shared/dialog-message/dialog-message.service';
import { SharedModule } from '../../../../shared/shared.module';
import { CostCenter } from '../../../../domain/cost-center/cost-center';
import { CostCenterEndpoint } from '../../../../domain/cost-center/cost-center-endpoint';

@Component({
  selector: 'costcenter-list',
  templateUrl: './costcenter-list.component.html',
  styleUrls: ['./costcenter-list.component.scss'],
  standalone: false
})
export class CostCenterListComponent implements OnInit {

  CostCenters : CostCenter[] = [];
  displayedColumns: string[] = ['CostCenterCode', 'CreatedAt', 'Actions'];
  dataSource : MatTableDataSource<CostCenter> = new MatTableDataSource;

  constructor(
    private readonly CostCenterEndpoint : CostCenterEndpoint,
    private dialog : MatDialog,
    private dialogMessageService : DialogMessageService,
    private router : Router
  ) {
   }

  ngOnInit() {
    this.CostCenterEndpoint.get().subscribe(x => {
      this.CostCenters = x.value;
      console.log(this.CostCenters)
      this.dataSource = new MatTableDataSource(this.CostCenters)
    })
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;

    this.dataSource.data = this.CostCenters;
    this.dataSource.data = this.dataSource.data.filter(
      (entry) => entry.CostCenterCode.toLowerCase().includes(filterValue.toLowerCase()));
  }

  edit(CostCenter : CostCenter)
  {
    this.router.navigate(['costcenter/form'], { queryParams: { id: CostCenter.Id } });
  }

  remove(CostCenters : CostCenter)
  {
    this.dialogMessageService.openConfirmDialog().afterClosed().subscribe(x => {
      if (x)
        {
          this.CostCenterEndpoint.delete(CostCenters)
          .pipe(catchError((error : any) => {
            this.dialogMessageService.openErrorDialog(error.error.message);
            return throwError(() => error.error.message);
          }))
          .subscribe(x => {
            this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => window.location.reload());
          })
        }
    });
  }

}
