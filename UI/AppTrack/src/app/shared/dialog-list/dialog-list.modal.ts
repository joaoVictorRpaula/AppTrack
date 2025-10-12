import { ClipboardModule } from '@angular/cdk/clipboard';
import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltip } from '@angular/material/tooltip';
import { Clipboard } from '@angular/cdk/clipboard';

export interface Options {
    listName : string,
    listIcon : string,
    listValues : string[]
}

@Component({
  selector: 'app-dialog-list',
  templateUrl: './dialog-list.modal.html',
  styleUrls: ['./dialog-list.modal.scss'],
    standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule,
    MatListModule,
    MatDialogModule,
    MatTooltip,
    MatSnackBarModule,
    ClipboardModule,
  ]
})
export class DialogListModal implements OnInit {

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: Options,
    public dialogRef: MatDialogRef<DialogListModal>,
    private clipboard: Clipboard,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit() {}

  closeDialog(confirm: boolean) {
    this.dialogRef.close(confirm);
  }

   copyToClipboard(value: string): void {
    this.clipboard.copy(value);
    this.snackBar.open('Item copied', 'Close', {
      duration: 2000,
      horizontalPosition: 'end',
      verticalPosition: 'bottom',
    });
  }
}