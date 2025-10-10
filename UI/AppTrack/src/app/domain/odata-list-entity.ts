export class OdataListEntity<T> {
  ['@odata.context'] : string = '';
  value : T[] = [];
}
