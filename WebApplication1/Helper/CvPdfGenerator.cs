
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WebApplication1.Dto;
using WebApplication1.Model;

namespace WebApplication1.Helper
{

    public class CvPdfGenerator
    {
        //        public byte[] Generate(CvImprovementModel cv)
        //        {
        //            return Document.Create(container =>
        //            {
        //                container.Page(page =>
        //                {
        //                    page.Margin(30);

        //                    page.Content().Column(mainCol =>
        //                    {
        //                        //  HEADER
        //                        mainCol.Item().AlignCenter().Text(cv.Name)
        //                            .Bold().FontSize(20);

        //                        mainCol.Item().AlignCenter().Text(cv.Title)
        //                            .FontSize(12)
        //                            .FontColor(Colors.Grey.Darken1);

        //                        mainCol.Item().PaddingVertical(10).LineHorizontal(1);

        //                        //  BODY (2 Columns)
        //                        mainCol.Item().Row(row =>
        //                        {
        //                            //  LEFT SIDE (Main Content)
        //                            row.RelativeItem(3).Column(col =>
        //                            {
        //                            Section(col, "Professional Summary", () =>
        //                            {
        //                                col.Item().Text(Safe(cv.Summary));
        //                            });

        //                            Section(col, "Experience", () =>
        //                            {
        //                                if (cv.Experience?.Any() == true)
        //                                {
        //                                    foreach (var exp in cv.Experience)
        //                                        col.Item().PaddingBottom(3).Text(t =>
        //                                        {
        //                                            t.Span("• ").Bold();
        //                                            t.Span(exp);
        //                                        });
        //                                }
        //                                else
        //                                {
        //                                    col.Item().Text("No experience available");
        //                                }
        //                            });

        //                            Section(col, "Projects", () =>
        //                            {
        //                                if (cv.Projects?.Any() == true)
        //                                {
        //                                    foreach (var proj in cv.Projects)
        //                                        col.Item().PaddingBottom(3).Text(t =>
        //                                        {
        //                                            t.Span("• ").Bold();
        //                                            t.Span(proj);
        //                                        });
        //                                }
        //                                else
        //                                {
        //                                    col.Item().Text("No projects available");
        //                                }
        //                            });
        //                            Section(col, "", () => col.Item().AlignRight().Text($"ATS Score: {cv.Score}/100")
        //.Bold().FontSize(10));
        //                            });

        //                            //  RIGHT SIDE (Sidebar)
        //                            row.RelativeItem(1).Column(col =>
        //                            {
        //                                Section(col, "Skills", () =>
        //                                {
        //                                    if (cv.Skills?.Any() == true)
        //                                    {
        //                                        foreach (var skill in cv.Skills)
        //                                            col.Item().PaddingBottom(2).Text($"• {skill}");
        //                                    }
        //                                });

        //                                Section(col, "Education", () =>
        //                                {
        //                                    if (cv.Education?.Any() == true)
        //                                    {
        //                                        foreach (var edu in cv.Education)
        //                                            col.Item().PaddingBottom(2).Text($"• {edu}");
        //                                    }
        //                                });

        //                                Section(col, "Courses", () =>
        //                                {
        //                                    if (cv.Courses?.Any() == true)
        //                                    {
        //                                        foreach (var c in cv.Courses)
        //                                            col.Item().PaddingBottom(2).Text($"• {c}");
        //                                    }
        //                                });

        //                            });
        //                        });
        //                    });
        //                });
        //            }).GeneratePdf();
        //        }

        //// 🔥 Section Component(Reusable)
        //private void Section(ColumnDescriptor col, string title, Action content)
        //{
        //    col.Item().PaddingTop(15).Text(title)
        //        .Bold().FontSize(14);

        //    col.Item().LineHorizontal(0.5f);

        //    content();
        //}

        //  Null Safety
        private string Safe(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? "No data available"
                : value;
        }

        public byte[] Generate(CvImprovementModel cv)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.Content().Column(col =>
                    {
                        //  HEADER
                        col.Item().Text(cv.Name)
                            .Bold().FontSize(22);

                        col.Item().Text(cv.Title)
                            .FontSize(12)
                            .FontColor(Colors.Grey.Darken1);

                        col.Item().Text(t =>
                        {
                            t.DefaultTextStyle(x => x.FontSize(10));

                            var hasPrevious = false;

                            void AddSeparator()
                            {
                                if (hasPrevious)
                                    t.Span(" | ");
                                hasPrevious = true;
                            }

                            if (!string.IsNullOrWhiteSpace(cv.Email))
                            {
                                AddSeparator();
                                t.Span("Email: ").SemiBold();
                                t.Span(cv.Email);
                            }

                            if (!string.IsNullOrWhiteSpace(cv.Phone))
                            {
                                AddSeparator();
                                t.Span("Phone: ").SemiBold();
                                t.Span(cv.Phone);
                            }

                            if (!string.IsNullOrWhiteSpace(cv.Location))
                            {
                                AddSeparator();
                                t.Span("Location: ").SemiBold();
                                t.Span(cv.Location);
                            }

                            var linkedIn = NormalizeUrl(cv.LinkedIn);
                            if (!string.IsNullOrWhiteSpace(linkedIn))
                            {
                                AddSeparator();
                                t.Span("LinkedIn: ").SemiBold();
                                t.Hyperlink(linkedIn, cv.LinkedIn);
                            }

                            var github = NormalizeUrl(cv.GitHub);
                            if (!string.IsNullOrWhiteSpace(github))
                            {
                                AddSeparator();
                                t.Span("GitHub: ").SemiBold();
                                t.Hyperlink(github, "Projects");
                            }
                        });

                        //col.Item().PaddingVertical(10).LineHorizontal(1);
                        col.Item().PaddingVertical(10);
                        col.Item().LineHorizontal(1);

                        //  SUMMARY
                        Section(col, "SUMMARY", () =>
                        {
                            col.Item().Text(Safe(cv.Summary)).FontSize(11);
                        });

                        //  EXPERIENCE
                        Section(col, "EXPERIENCE", () =>
                        {
                            if (cv.Experience?.Any() == true)
                            {
                                foreach (var exp in cv.Experience)
                                {
                                    col.Item().PaddingBottom(6).Text(t =>
                                    {
                                        t.DefaultTextStyle(x => x.FontSize(11));

                                        t.Span("• ").Bold();
                                        t.Span(exp);
                                    });
                                }
                            }
                        });

                        //  PROJECTS
                        Section(col, "PROJECTS", () =>
                        {
                            if (cv.Projects?.Any() == true)
                            {
                                foreach (var proj in cv.Projects)
                                {
                                    col.Item().PaddingBottom(6).Text($"• {proj}")
                                        .FontSize(11);
                                }
                            }
                        });


                        //  TWO COLUMNS (Skills + Education)
                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                Section(c, "SKILLS", () =>
                                {
                                    foreach (var skill in cv.Skills ?? [])
                                        c.Item().Text($"• {skill}").FontSize(10);
                                });
                            });

                            row.RelativeItem().Column(c =>
                            {
                                Section(c, "EDUCATION", () =>
                                {
                                    foreach (var edu in cv.Education ?? [])
                                        c.Item().Text($"• {edu}").FontSize(10);
                                });

                                Section(c, "COURSES", () =>
                                {
                                    foreach (var course in cv.Courses ?? [])
                                        c.Item().Text($"• {course}").FontSize(10);
                                });
                            });
                        });

                        //  ATS SCORE (Footer style)
                        col.Item().PaddingTop(10);

                        col.Item().AlignRight().Text($"ATS Score: {cv.Score}/100")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);
                    });
                }); 
            
        }).GeneratePdf();
        }
        private void Section(ColumnDescriptor col, string title, Action content)
        {
            col.Item().PaddingTop(15).Text(title)
                .Bold()
                .FontSize(13)
                .FontColor(Colors.Blue.Darken2);

            col.Item().LineHorizontal(0.5f);

            col.Item().PaddingTop(5);

            content();
        }
        private string NormalizeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            if (!url.StartsWith("http"))
                return "https://" + url;

            return url;
        }

    }
}