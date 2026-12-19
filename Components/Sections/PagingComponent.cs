using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hades_Map_Editor
{
    public class PagingComponent : StatusStrip, IComponent
    {
        ToolStripButton dotButton1, dotButton2, firstButton, lastButton;
        ToolStripButton numButtonA, numButtonB, numButtonC;
        //ToolStripLabel label1, label2;
        int currentPage, maxPage = 0;
        IPaging table;

        public PagingComponent(Control parent, IPaging paging)
        {
            Parent = parent;
            table = paging;
            paging.SetupPaging(this);
            Initialize();
            Populate();
        }
        public void Initialize()
        {
            dotButton1 = new ToolStripButton();
            dotButton1.Text = "...";
            dotButton2 = new ToolStripButton();
            dotButton2.Text = "...";
            firstButton = new ToolStripButton();
            firstButton.Text = "1";
            lastButton = new ToolStripButton();
            lastButton.Text = "X";
            numButtonA = new ToolStripButton();
            numButtonA.Text = "A";
            numButtonB = new ToolStripButton();
            numButtonB.Text = "B";
            numButtonC = new ToolStripButton();
            numButtonC.Text = "C";
            Items.AddRange(new ToolStripItem[] { firstButton, dotButton1, numButtonA, numButtonB, numButtonC, dotButton2, lastButton });
        }

        public void Populate()
        {
            firstButton.Click += Action_GoToFirstPage;
            lastButton.Click += Action_GoToLastPage;
            numButtonA.Click += Action_GoToPreviousPage;
            numButtonC.Click += Action_GoToNextPage;
        }
        public void SetupPaging(int maxPage)
        {
            this.maxPage = maxPage;
            dotButton1.Visible = false;
            dotButton2.Visible = false;
            firstButton.Visible = false;
            lastButton.Visible = false;
            numButtonA.Visible = false;
            numButtonB.Visible = false;
            numButtonC.Visible = false;
            if (maxPage >= 1)
            {
                firstButton.Visible = true;
            }
            if (maxPage > 1)
            {
                lastButton.Visible = true;
                lastButton.Text = this.maxPage.ToString();
            }
            GoToPage(0);
        }
        public void GoToPage(int currentPage)
        {
            this.currentPage = currentPage;
            var textCurrentPage = GetCurrentPageText(currentPage);
            dotButton1.Visible = !(currentPage <= 2);
            dotButton2.Visible = !(currentPage > (maxPage-3));
            numButtonA.Visible = (currentPage >= 2);
            numButtonA.Text = (textCurrentPage - 1).ToString();
            numButtonB.Visible = (currentPage >= 1 && currentPage < (maxPage - 1));
            numButtonB.Text = textCurrentPage.ToString();
            numButtonC.Visible = (currentPage <= (maxPage - 3));
            numButtonC.Text = (textCurrentPage + 1).ToString();
            if (currentPage == 0)
            {
                firstButton.Font = new Font(numButtonB.Font, FontStyle.Bold);
                lastButton.Font = new Font(numButtonB.Font, FontStyle.Regular);
                numButtonB.Font = new Font(numButtonB.Font, FontStyle.Regular);
            }
            else if (currentPage == maxPage-1)
            {
                firstButton.Font = new Font(numButtonB.Font, FontStyle.Regular);
                lastButton.Font = new Font(numButtonB.Font, FontStyle.Bold);
                numButtonB.Font = new Font(numButtonB.Font, FontStyle.Regular);
            }
            else
            {
                firstButton.Font = new Font(numButtonB.Font, FontStyle.Regular);
                lastButton.Font = new Font(numButtonB.Font, FontStyle.Regular);
                numButtonB.Font = new Font(numButtonB.Font, FontStyle.Bold);
            }
        }
        private void Action_GoToFirstPage(object sender, EventArgs e)
        {
            if(currentPage > 0)
            {
                table.GoToPage(0);
            }
        }
        private void Action_GoToLastPage(object sender, EventArgs e)
        {
            if (currentPage < maxPage-1)
            {
                table.GoToPage(maxPage - 1);
            }
        }
        private void Action_GoToPreviousPage(object sender, EventArgs e)
        {
            if (currentPage > 0)
            {
                var previousPage = currentPage - 1;
                table.GoToPage(previousPage);
            }
        }
        private void Action_GoToNextPage(object sender, EventArgs e)
        {
            if (currentPage < maxPage-1)
            {
                var nextPage = currentPage + 1;
                table.GoToPage(nextPage);
            }
        }
        private int GetCurrentPageText(int currentPage)
        {
            return currentPage + 1;
        }
    }
}
