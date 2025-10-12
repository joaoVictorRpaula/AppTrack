import { Injectable } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { DialogListModal } from './dialog-list.modal';
import { SupportEmail } from '../../domain/support-email/support-email';

@Injectable({
  providedIn: 'root'
})
export class DialogListService {

constructor(private dialog : MatDialog) { }

public openListDialog(listName: string, listIcon: string, listValues : string[]) : MatDialogRef<DialogListModal> {
  return this.dialog.open(DialogListModal, {
    width: '400px',
    height: '400px',
    data : {
      listName : listName,
      listIcon : listIcon,
      listValues : listValues
    }
  })
}
}
