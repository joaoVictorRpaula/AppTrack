import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { App } from '../../../../domain/app/app';
import { AppEndpoint } from '../../../../domain/app/app-endpoint';
import { DialogMessageService } from '../../../../shared/dialog-message/dialog-message.service';
import { SharedModule } from '../../../../shared/shared.module';
import { SupportEmail } from '../../../../domain/support-email/support-email';
import { DialogListService } from '../../../../shared/dialog-list/dialog-list.service';

@Component({
  selector: 'app-list',
  templateUrl: './app-list.component.html',
  styleUrls: ['./app-list.component.scss'],
  standalone: false
})
export class AppListComponent implements OnInit {

  apps : App[] = [];
  displayedColumns: string[] = ['Name', 'Application Code', 'Cost Center','Database','Status', 'Installation Local', 'Support Emails', 'Actions'];
  dataSource : MatTableDataSource<App> = new MatTableDataSource;

  constructor(
    private readonly appEndpoint : AppEndpoint,
    private dialog : MatDialog,
    private dialogMessageService : DialogMessageService,
    private dialogListService : DialogListService,
    private router : Router
  ) {
   }

  ngOnInit() {
    const queryString = "?expand=CostCenter,Database,SupportEmail";
    this.appEndpoint.get(queryString).subscribe(x => {
      this.apps = x.value;
      this.dataSource = new MatTableDataSource(this.apps)
    })
  }

  getStatusText(status: number): string {
    switch (status) {
      case 0:
        return 'INATIVO';
      case 1:
        return 'ATIVO';
      case 2:
        return 'BLOQUEADO';
      default:
        return 'DESCONHECIDO';
    }
  }

  openSupportEmailModal(supportEmailList: SupportEmail[]){
    console.log(supportEmailList);
    this.dialogListService.openListDialog("Support Email List", "email", supportEmailList.map(x => x.Email));
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;

    this.dataSource.data = this.apps;
    this.dataSource.data = this.dataSource.data.filter(
      (entry) => entry.Name.toLowerCase().includes(filterValue.toLowerCase()) ||
                 entry.Code.toLowerCase().includes(filterValue.toLowerCase())
      )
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
