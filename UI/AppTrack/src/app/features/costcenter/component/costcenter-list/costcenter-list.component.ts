import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { App } from '../../../../domain/app/app';
import { AppEndpoint } from '../../../../domain/app/app-endpoint';
import { DialogMessageService } from '../../../../shared/dialog-message/dialog-message.service';
import { SharedModule } from '../../../../shared/shared.module';

@Component({
  selector: 'costcenter-list',
  templateUrl: './costcenter-list.component.html',
  styleUrls: ['./costcenter-list.component.scss'],
  standalone: false
})
export class CostCenterListComponent implements OnInit {

  apps : App[] = [];
  // displayedColumns: string[] = ['Name', 'Application Code'];
  displayedColumns: string[] = ['Name', 'Application Code', 'Cost Center','Database','Status', 'Installation Local', 'Actions'];
  dataSource : MatTableDataSource<App> = new MatTableDataSource;

  constructor(
    private readonly appEndpoint : AppEndpoint,
    private dialog : MatDialog,
    private dialogMessageService : DialogMessageService,
    private router : Router
  ) {
   }

  ngOnInit() {
    const queryString = "?expand=CostCenter,Database,SupportEmail";
    this.appEndpoint.get(queryString).subscribe(x => {
      this.apps = x.value;
      console.log(this.apps);
      this.dataSource = new MatTableDataSource(this.apps)
    })
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;

    this.dataSource.data = this.apps;
    this.dataSource.data = this.dataSource.data.filter(
      (entry) => entry.Name.toLowerCase().includes(filterValue.toLowerCase()));
  }

  edit(app : App)
  {
    this.router.navigate(['app/form'], { queryParams: { id: app.Id } });
  }

  remove(apps : App)
  {
    this.dialogMessageService.openConfirmDialog().afterClosed().subscribe(x => {
      if (x)
        {
          this.appEndpoint.delete(apps)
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
