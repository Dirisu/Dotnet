using System.Transactions;
using FirstAllyBanking.Core.Context;
using FirstAllyBanking.Core.Entities;
using FirstAllyBanking.Infrastructure.Commands;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class TransactionService : ITransactionService
    {
        private readonly FirstAllyBankingDBContext _context;
        public TransactionService(FirstAllyBankingDBContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<dynamic> DoTransfer(TransactionCommand transaction)
        {
            var response = "";

            using (var transactionScope = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var fromAccount = await _context.Account
                        .FromSqlRaw("SELECT * FROM Account WITH (UPDLOCK, ROWLOCK) WHERE account_no = {0}", transaction.DebitAccount)
                        .FirstOrDefaultAsync();

                    if (fromAccount == null)
                    {
                        return new
                        {
                            success = false,
                            message = "Debit account not found."
                        };
                    }

                    var toAccount = await _context.Account
                        .FromSqlRaw("SELECT * FROM Account WITH (UPDLOCK, ROWLOCK) WHERE account_no = {0}", transaction.DebitAccount) // creditaccount
                        .FirstOrDefaultAsync();

                    if (toAccount == null)
                    {
                        return new
                        {
                            success = false,
                            message = "Credit account not found."
                        };
                    }

                    var balance = toAccount.account_balance;

                    if (fromAccount.account_balance < transaction.Amount)
                    {
                        return new
                        {
                            success = false,
                            message = "Insufficient funds in debit account."
                        };
                    }

                    fromAccount.account_balance -= transaction.Amount;
                    toAccount.account_balance += transaction.Amount;

                    _context.Account.Update(fromAccount);
                    _context.Account.Update(toAccount);

                    var TransactionEntity = new Transactions
                    {
                        account_no = toAccount.account_no,
                        debit_account = fromAccount.account_no,
                        credit_account = toAccount.account_no,
                        transaction_type = transaction.TransactionType,
                        transaction_amount = transaction.Amount,
                        available_balance = balance,
                        currency = transaction.Currency,
                        transaction_ref = transaction.TransactionId,
                        narration = transaction.Narration,
                        transaction_date = transaction.TransactionDate,
                        closing_balance = toAccount.account_balance

                    };

                    await _context.TransactionInformation.AddAsync(TransactionEntity);

                    await _context.SaveChangesAsync();
                    await transactionScope.CommitAsync();

                    return new
                    {
                        success = true,
                        message = "Transfer SuccessFul."
                    };

                }
                catch (Exception ex)
                {
                    await transactionScope.RollbackAsync();
                    throw new Exception("An error occurred while adding the transaction.", ex);
                }
            }
        }

        public async Task<dynamic> DoWithdrawal(WithdrawalCommand transaction)
        {
            var response = "";
            using (var transactionScope = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var fromAccount = await _context.Account
                        .FromSqlRaw("SELECT * FROM Account WITH (UPDLOCK, ROWLOCK) WHERE account_no = {0}", transaction.DebitAccount)
                        .FirstOrDefaultAsync();
                    if (fromAccount == null)
                    {
                        return new
                        {
                            success = false,
                            message = "Debit account not found."
                        };
                    }
                    if (fromAccount.account_balance < transaction.Amount)
                    {
                        return new
                        {
                            success = false,
                            message = "Insufficient funds in debit account."
                        };
                    }

                    fromAccount.account_balance -= transaction.Amount;

                    _context.Account.Update(fromAccount);

                    var TransactionEntity = new Transactions
                    {
                        account_no = fromAccount.account_no,
                        debit_account = fromAccount.account_no,
                        credit_account = null, // No credit account for withdrawal
                        transaction_type = transaction.TransactionType,
                        transaction_amount = transaction.Amount,
                        available_balance = fromAccount.account_balance + transaction.Amount,
                        currency = transaction.Currency,
                        transaction_ref = transaction.TransactionId,
                        narration = transaction.Narration,
                        transaction_date = transaction.TransactionDate,
                        closing_balance = fromAccount.account_balance
                    };

                    var AccountEntry = new
                    {
                        account_no = fromAccount.account_no,
                        available_balance = fromAccount.account_balance,
                        currency = transaction.Currency,
                        transaction_type = transaction.TransactionType,
                        transaction_amount = transaction.Amount,
                        transaction_ref = transaction.TransactionId,
                        narration = transaction.Narration,
                        transaction_date = transaction.TransactionDate
                    };


                    await _context.TransactionInformation.AddAsync(TransactionEntity);
                    await _context.SaveChangesAsync();
                    await transactionScope.CommitAsync();
                    return new
                    {
                        success = true,
                        message = "Withdrawal SuccessFul."
                    };
                }
                catch (Exception ex)
                {
                    await transactionScope.RollbackAsync();
                    throw new Exception("An error occurred while processing the withdrawal.", ex);
                }
            }
        }

        public async Task<dynamic> DoDeposit(DepositCommand transaction)
        {
            var response = "";
            using (var transactionScope = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var toAccount = await _context.Account
                        .FromSqlRaw("SELECT * FROM Account WITH (UPDLOCK, ROWLOCK) WHERE account_no = {0}", transaction.CreditAccount)
                        .FirstOrDefaultAsync();
                    if (toAccount == null)
                    {
                        return new
                        {
                            success = false,
                            message = "Credit account not found."
                        };
                    }
                    toAccount.account_balance += transaction.Amount;
                    _context.Account.Update(toAccount);

                    var TransactionEntity = new Transactions
                    {
                        account_no = toAccount.account_no,
                        debit_account = null, // No debit account for deposit
                        credit_account = toAccount.account_no,
                        transaction_type = transaction.TransactionType,
                        transaction_amount = transaction.Amount,
                        available_balance = toAccount.account_balance - transaction.Amount,
                        currency = transaction.Currency,
                        transaction_ref = transaction.TransactionId,
                        narration = transaction.Narration,
                        transaction_date = transaction.TransactionDate,
                        closing_balance = toAccount.account_balance
                    };

                    await _context.TransactionInformation.AddAsync(TransactionEntity);
                    await _context.SaveChangesAsync();
                    await transactionScope.CommitAsync();
                    return new
                    {
                        success = true,
                        message = "Deposit SuccessFul."
                    };
                }
                catch (Exception ex)
                {
                    await transactionScope.RollbackAsync();
                    throw new Exception("An error occurred while processing the deposit.", ex);
                }
            }
        }
    }
}
