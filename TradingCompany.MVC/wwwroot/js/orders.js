// Індекси позицій мають бути послідовними для MVC Model Binding.
const body=document.querySelector('#lines');
function refresh(){let total=0; [...body.rows].forEach((r,i)=>{for(const [cls,prop] of [['product','ProductId'],['qty','Quantity'],['price','UnitPrice']]) r.querySelector('.'+cls).name=`Lines[${i}].${prop}`; const sum=(Number(r.querySelector('.qty').value)||0)*(Number(r.querySelector('.price').value)||0);r.querySelector('.line-total').textContent=sum.toFixed(2);total+=sum;});document.querySelector('#total').textContent=total.toFixed(2);}
body.addEventListener('change',e=>{if(e.target.matches('.product')) e.target.closest('tr').querySelector('.price').value=e.target.selectedOptions[0].dataset.price||0;refresh();});
body.addEventListener('input',refresh);body.addEventListener('click',e=>{if(e.target.matches('.remove')){e.target.closest('tr').remove();refresh();}});
document.querySelector('#add').addEventListener('click',()=>{if(body.rows.length<100){body.append(document.querySelector('#row-template').content.cloneNode(true));refresh();}});refresh();
